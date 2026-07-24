using BetaReader.Application.Authentication;
using BetaReader.Infrastructure.Identity;
using BetaReader.Infrastructure.Persistence;
using BetaReader.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BetaReader.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    UserManager<ApplicationUser> userManager,
    BetaReaderDbContext dbContext,
    JwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<RegisteredUserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RegisteredUserResponse>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var displayName = request.DisplayName.Trim();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            DisplayName = displayName,
            CreatedAtUtc = DateTime.UtcNow,
            IsActive = true
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return UnprocessableEntity(ToValidationProblem(createResult));
        }

        var addToRoleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.Reader);
        if (!addToRoleResult.Succeeded)
        {
            return UnprocessableEntity(ToValidationProblem(addToRoleResult));
        }

        await transaction.CommitAsync(cancellationToken);

        var response = new RegisteredUserResponse(
            user.Id,
            user.Email!,
            user.DisplayName,
            [ApplicationRoles.Reader]);

        return Created($"/api/users/{user.Id}", response);
    }

    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null ||
            !user.IsActive ||
            !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid email or password.");
        }

        var roles = await userManager.GetRolesAsync(user);

        user.LastLoginAtUtc = DateTime.UtcNow;
        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to update the account after login.");
        }

        var accessToken = jwtTokenService.CreateAccessToken(user, roles);

        return Ok(new LoginResponse(
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            ToCurrentUserResponse(user, roles)));
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CurrentUserResponse>> GetCurrentUserAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            return Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);
        return Ok(ToCurrentUserResponse(user, roles));
    }

    private static ValidationProblemDetails ToValidationProblem(IdentityResult result) =>
        new(result.Errors
            .GroupBy(error => error.Code)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).ToArray()))
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = "Registration failed."
        };

    private static CurrentUserResponse ToCurrentUserResponse(
        ApplicationUser user,
        IEnumerable<string> roles) =>
        new(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            roles.ToArray());
}
