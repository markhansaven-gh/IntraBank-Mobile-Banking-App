import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  LoginRequest,
  LoginResponse,
} from '../../../interfaces/login';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  accountCreatedMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  isSubmitting = signal(false);

  loginForm = new FormGroup({
    username: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly http: HttpClient,
  ) {
    // The Create Account page adds this query parameter after it
    // successfully creates an account.
    if (this.route.snapshot.queryParamMap.get('accountCreated') === 'true') {
      this.accountCreatedMessage.set(
        'Your account was created successfully. Please log in.',
      );
    }
  }

  // Angular calls this method when the form emits its ngSubmit event.
  onSubmit(): void {
    this.errorMessage.set(null);
    this.accountCreatedMessage.set(null);

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const loginRequest: LoginRequest = {
      userAccountLoginName: this.loginForm.controls.username.value,
      passwordStringNotHashed: this.loginForm.controls.password.value,
    };

    this.isSubmitting.set(true);

    console.log('[Login] Sending credentials to the backend.');

    this.http
      .post<LoginResponse>(
        'http://localhost:5170/api/Login',
        loginRequest,
      )
      .subscribe({
        next: (loginResponse) => {
          console.log('[Login] Login successful.', {
            userAccountID: loginResponse.userAccountID,
            customerItBelongsToID:
              loginResponse.customerItBelongsToID,
            userAccountLoginName:
              loginResponse.userAccountLoginName,
          });

          // This is where, we have the JWT token from the backend, 
            // and we store it into sessionStorage.
          sessionStorage.setItem(
            'accessToken',
            loginResponse.accessToken,
          );
          sessionStorage.setItem('tokenType', loginResponse.tokenType);
          sessionStorage.setItem(
            'expiresAtUtc',
            loginResponse.expiresAtUtc,
          );
          sessionStorage.setItem(
            'userAccountID',
            loginResponse.userAccountID,
          );
          sessionStorage.setItem(
            'customerItBelongsToID',
            loginResponse.customerItBelongsToID,
          );
          sessionStorage.setItem(
            'userAccountLoginName',
            loginResponse.userAccountLoginName,
          );

          void this.router.navigate(['/accounts']);
        },
        error: (error: HttpErrorResponse) => {
          this.isSubmitting.set(false);

          console.error('[Login] Login request failed.', error);

          if (error.status === 0) {
            this.errorMessage.set(
              'Login is unavailable because the backend could not be reached.',
            );
          } else if (error.status === 400) {
            this.errorMessage.set(
              'Please enter a valid username and password.',
            );
          } else if (error.status === 401) {
            this.errorMessage.set('Invalid username or password.');
          } else {
            this.errorMessage.set(
              'Login failed because of an unexpected server error.',
            );
          }
        },
        complete: () => {
          this.isSubmitting.set(false);
          console.log('[Login] HTTP request completed.');
        },
      });
  }
}
