import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <section class="login-card" aria-labelledby="login-heading">
      <p class="eyebrow">Welcome back</p>
      <h1 id="login-heading">Log in to Beta Reader</h1>
      <p class="intro">Access your reader workspace and feedback drafts.</p>

      <form [formGroup]="form" (ngSubmit)="submit()" novalidate>
        <label for="email">Email</label>
        <input id="email" type="email" autocomplete="email" formControlName="email" />
        @if (form.controls.email.touched && form.controls.email.invalid) {
          <p class="field-error">Enter a valid email address.</p>
        }

        <label for="password">Password</label>
        <input id="password" type="password" autocomplete="current-password" formControlName="password" />
        @if (form.controls.password.touched && form.controls.password.invalid) {
          <p class="field-error">Enter your password.</p>
        }

        @if (errorMessage()) {
          <p class="form-error" role="alert">{{ errorMessage() }}</p>
        }

        <button type="submit" [disabled]="isSubmitting()">
          {{ isSubmitting() ? 'Logging in…' : 'Log in' }}
        </button>
      </form>

      <p class="catalog-link">Want to browse first? <a routerLink="/books">View the catalog</a></p>
    </section>
  `,
  styles: `
    .login-card { background: #fff; border: 1px solid #e2e8f0; border-radius: .75rem; box-shadow: 0 10px 30px rgb(15 23 42 / 8%); margin: 2rem auto; max-width: 28rem; padding: 2rem; }
    h1 { color: #0f172a; font-size: 1.8rem; margin: .25rem 0 .5rem; }
    .eyebrow { color: #4f46e5; font-size: .8rem; font-weight: 700; letter-spacing: .08em; margin: 0; text-transform: uppercase; }
    .intro, .catalog-link { color: #64748b; }
    form { display: grid; gap: .55rem; margin-top: 1.5rem; }
    label { color: #334155; font-weight: 600; margin-top: .5rem; }
    input { border: 1px solid #cbd5e1; border-radius: .4rem; font: inherit; padding: .7rem; }
    input:focus { border-color: #4f46e5; outline: 2px solid rgb(79 70 229 / 20%); }
    button { background: #4f46e5; border: 0; border-radius: .4rem; color: white; cursor: pointer; font: inherit; font-weight: 700; margin-top: 1rem; padding: .75rem; }
    button:disabled { cursor: wait; opacity: .65; }
    .field-error, .form-error { color: #b91c1c; font-size: .9rem; margin: 0; }
    .form-error { background: #fef2f2; border-radius: .4rem; padding: .7rem; }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.isSubmitting.set(true);

    this.auth.login(this.form.getRawValue())
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => void this.router.navigate(['/books']),
        error: (error: HttpErrorResponse) => {
          this.errorMessage.set(
            error.status === 401
              ? 'Your email or password was not recognized.'
              : 'We could not log you in. Please try again.'
          );
        }
      });
  }
}
