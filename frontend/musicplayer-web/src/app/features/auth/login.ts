import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { problemMessage } from '../../core/api/problem';
import { AuthService } from '../../core/auth/auth.service';

type Mode = 'login' | 'register';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);

  protected readonly mode = signal<Mode>('login');
  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    displayName: [''],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  protected toggleMode(): void {
    this.mode.update(current => (current === 'login' ? 'register' : 'login'));
    this.error.set(null);

    const displayName = this.form.controls.displayName;
    if (this.mode() === 'register') {
      displayName.setValidators([Validators.required]);
    } else {
      displayName.clearValidators();
    }
    displayName.updateValueAndValidity();
  }

  protected fillDemoCredentials(): void {
    this.form.patchValue({ email: 'demo@musicplayer.dev', password: 'Demo@12345' });
  }

  protected submit(): void {
    if (this.form.invalid || this.busy()) {
      this.form.markAllAsTouched();
      return;
    }

    const { email, displayName, password } = this.form.getRawValue();
    const request$ =
      this.mode() === 'login'
        ? this.auth.login(email, password)
        : this.auth.register(email, displayName, password);

    this.busy.set(true);
    this.error.set(null);

    request$.subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/playlists';
        void this.router.navigateByUrl(returnUrl);
      },
      error: (err: unknown) => {
        this.busy.set(false);
        this.error.set(problemMessage(err, 'Unable to authenticate.'));
      }
    });
  }
}
