using BetaReader.Domain.Access;
using BetaReader.Domain.Auditing;
using BetaReader.Domain.Books;
using BetaReader.Domain.Comments;
using BetaReader.Domain.Feedback;
using BetaReader.Domain.Security;
using BetaReader.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BetaReader.Infrastructure.Persistence;

public sealed class BetaReaderDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public BetaReaderDbContext(DbContextOptions<BetaReaderDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<BetaAccessRequest> BetaAccessRequests => Set<BetaAccessRequest>();
    public DbSet<BookAccessGrant> BookAccessGrants => Set<BookAccessGrant>();
    public DbSet<FeedbackForm> FeedbackForms => Set<FeedbackForm>();
    public DbSet<FeedbackQuestion> FeedbackQuestions => Set<FeedbackQuestion>();
    public DbSet<FeedbackSubmission> FeedbackSubmissions => Set<FeedbackSubmission>();
    public DbSet<FeedbackAnswer> FeedbackAnswers => Set<FeedbackAnswer>();
    public DbSet<ReaderComment> ReaderComments => Set<ReaderComment>();
    public DbSet<CommentReply> CommentReplies => Set<CommentReply>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureIdentity(builder);
        ConfigureBooksAndAccess(builder);
        ConfigureFeedback(builder);
        ConfigureComments(builder);
        ConfigureSecurityAndAuditing(builder);
    }

    private static void ConfigureIdentity(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
        });
    }

    private static void ConfigureBooksAndAccess(ModelBuilder builder)
    {
        builder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(250).IsRequired();
            entity.Property(book => book.Description).HasMaxLength(10_000).IsRequired();
            entity.Property(book => book.Genre).HasMaxLength(100);
            entity.Property(book => book.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(book => book.CoverImagePath).HasMaxLength(1_000);
            entity.Property(book => book.BetaFilePath).HasMaxLength(1_000);
            entity.Property(book => book.OriginalFileName).HasMaxLength(500);
            entity.Property(book => book.FileContentType).HasMaxLength(100);
            entity.HasIndex(book => new { book.AuthorUserId, book.Status });
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(book => book.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BetaAccessRequest>(entity =>
        {
            entity.ToTable("BetaAccessRequests");
            entity.HasKey(request => request.Id);
            entity.Property(request => request.Message).HasMaxLength(2_000).IsRequired();
            entity.Property(request => request.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(request => request.DecisionReason).HasMaxLength(2_000);
            entity.HasIndex(request => new { request.BookId, request.Status });
            entity.HasIndex(request => new { request.ReaderUserId, request.Status });
            entity.HasIndex(request => new { request.BookId, request.ReaderUserId })
                .IsUnique()
                .HasFilter("\"Status\" = 'Pending'");
            entity.HasOne<Book>()
                .WithMany()
                .HasForeignKey(request => request.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(request => request.ReaderUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(request => request.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BookAccessGrant>(entity =>
        {
            entity.ToTable("BookAccessGrants");
            entity.HasKey(grant => grant.Id);
            entity.Property(grant => grant.RevocationReason).HasMaxLength(2_000);
            entity.HasIndex(grant => new { grant.BookId, grant.ReaderUserId });
            entity.HasOne<Book>()
                .WithMany()
                .HasForeignKey(grant => grant.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(grant => grant.ReaderUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(grant => grant.GrantedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(grant => grant.RevokedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureFeedback(ModelBuilder builder)
    {
        builder.Entity<FeedbackForm>(entity =>
        {
            entity.ToTable("FeedbackForms");
            entity.HasKey(form => form.Id);
            entity.Property(form => form.Title).HasMaxLength(250).IsRequired();
            entity.Property(form => form.Instructions).HasMaxLength(10_000);
            entity.HasIndex(form => form.BookId).IsUnique();
            entity.HasOne<Book>()
                .WithMany()
                .HasForeignKey(form => form.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<FeedbackQuestion>(entity =>
        {
            entity.ToTable("FeedbackQuestions");
            entity.HasKey(question => question.Id);
            entity.Property(question => question.Prompt).HasMaxLength(5_000).IsRequired();
            entity.Property(question => question.QuestionType).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(question => new { question.FeedbackFormId, question.DisplayOrder }).IsUnique();
            entity.HasOne<FeedbackForm>()
                .WithMany()
                .HasForeignKey(question => question.FeedbackFormId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<FeedbackSubmission>(entity =>
        {
            entity.ToTable("FeedbackSubmissions");
            entity.HasKey(submission => submission.Id);
            entity.Property(submission => submission.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(submission => submission.OverallReview).HasMaxLength(20_000);
            entity.HasIndex(submission => new { submission.BookId, submission.ReaderUserId }).IsUnique();
            entity.HasIndex(submission => new { submission.BookId, submission.Status });
            entity.HasIndex(submission => new { submission.ReaderUserId, submission.Status });
            entity.HasOne<Book>()
                .WithMany()
                .HasForeignKey(submission => submission.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<FeedbackForm>()
                .WithMany()
                .HasForeignKey(submission => submission.FeedbackFormId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(submission => submission.ReaderUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<FeedbackAnswer>(entity =>
        {
            entity.ToTable("FeedbackAnswers");
            entity.HasKey(answer => answer.Id);
            entity.Property(answer => answer.TextValue).HasMaxLength(20_000);
            entity.HasIndex(answer => new { answer.FeedbackSubmissionId, answer.FeedbackQuestionId }).IsUnique();
            entity.HasOne<FeedbackSubmission>()
                .WithMany()
                .HasForeignKey(answer => answer.FeedbackSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<FeedbackQuestion>()
                .WithMany()
                .HasForeignKey(answer => answer.FeedbackQuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureComments(ModelBuilder builder)
    {
        builder.Entity<ReaderComment>(entity =>
        {
            entity.ToTable("ReaderComments");
            entity.HasKey(comment => comment.Id);
            entity.Property(comment => comment.Body).HasMaxLength(10_000).IsRequired();
            entity.Property(comment => comment.Category).HasConversion<string>().HasMaxLength(20);
            entity.Property(comment => comment.PageReference).HasMaxLength(100);
            entity.Property(comment => comment.ChapterReference).HasMaxLength(500);
            entity.Property(comment => comment.QuotedText).HasMaxLength(5_000);
            entity.HasIndex(comment => new { comment.FeedbackSubmissionId, comment.CreatedAtUtc });
            entity.HasOne<FeedbackSubmission>()
                .WithMany()
                .HasForeignKey(comment => comment.FeedbackSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CommentReply>(entity =>
        {
            entity.ToTable("CommentReplies");
            entity.HasKey(reply => reply.Id);
            entity.Property(reply => reply.Body).HasMaxLength(10_000).IsRequired();
            entity.HasIndex(reply => reply.ReaderCommentId).IsUnique();
            entity.HasOne<ReaderComment>()
                .WithMany()
                .HasForeignKey(reply => reply.ReaderCommentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(reply => reply.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSecurityAndAuditing(ModelBuilder builder)
    {
        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(token => token.Id);
            entity.Property(token => token.TokenHash).HasMaxLength(128).IsRequired();
            entity.Property(token => token.CreatedByIp).HasMaxLength(45);
            entity.Property(token => token.RevokedByIp).HasMaxLength(45);
            entity.HasIndex(token => new { token.UserId, token.ExpiresAtUtc });
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(log => log.Id);
            entity.Property(log => log.Action).HasMaxLength(200).IsRequired();
            entity.Property(log => log.EntityType).HasMaxLength(200).IsRequired();
            entity.Property(log => log.OldValuesJson).HasColumnType("jsonb");
            entity.Property(log => log.NewValuesJson).HasColumnType("jsonb");
            entity.Property(log => log.IpAddress).HasMaxLength(45);
            entity.Property(log => log.CorrelationId).HasMaxLength(100);
            entity.HasIndex(log => new { log.EntityType, log.EntityId, log.OccurredAtUtc });
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(log => log.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
