import { Component, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import {
  CreateUserAccountRequest,
  UserAccountResponse,
} from '../../../interfaces/account-creation';

// The user must type the password twice, so 
// we check that the passwords match:
function passwordsMatch(form: AbstractControl,): 
  ValidationErrors | null {
    const password          = form.get('password')?.value;
    const confirmPassword   = form.get('confirmPassword')?.value;

    return password === confirmPassword ? null : { passwordsDoNotMatch: true };
}

@Component({
  selector: 'app-create-account',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './create.html',
  styleUrl: './create.scss',
})
export class CreateAccount {
  errorMessage = signal<string | null>(null);

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
  ) {}

  createAccountForm = new FormGroup(
    {
      customerName: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
      username: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
    },
    { validators: passwordsMatch },
  );

  // - - - - - - - - - - - - 

  //     Form Submit

  // - - - - - - - - - - - - 

  onSubmit(): void {
    this.errorMessage.set(null);

    console.log('[Create Account] Step 1: Submit event received.');
    console.log(
      '[Create Account] Step 2: Checking whether the form is valid.',
      { valid: this.createAccountForm.valid },
    );

    if (this.createAccountForm.invalid) {
      console.warn(
        '[Create Account] Stopped: The form is invalid, so no request was sent.',
      );
      return;
    }

    console.log('[Create Account] Step 3: The form is valid.');
    console.log(
      '[Create Account] Step 4: Reading the account information from the form.',
    );

    const createUserAccountRequest: CreateUserAccountRequest = {
      customerName: this.createAccountForm.controls.customerName.value,
      userAccountLoginName: this.createAccountForm.controls.username.value,
      passwordStringNotHashed: this.createAccountForm.controls.password.value,
    };

    console.log(
      '[Create Account] Step 5: Created the request body.',
      {
        customerName: createUserAccountRequest.customerName,
        userAccountLoginName:
          createUserAccountRequest.userAccountLoginName,
        passwordStringNotHashed: '[hidden]',
      },
    );
    console.log(
      '[Create Account] Step 6: Sending POST request to the backend.',
      { url: 'http://localhost:5170/api/create-account' },
    );

    this.http
      .post<UserAccountResponse>(
        'http://localhost:5170/api/create-account',
        createUserAccountRequest,
      )
      .subscribe({
        next: (createdAccount) => {
          console.log(
            '[Create Account] Step 7: The backend returned a successful response.',
            createdAccount,
          );
          console.log(
            '[Create Account] Created Customer ID:',
            createdAccount.customerID,
          );
          console.log(
            '[Create Account] Created User Account ID:',
            createdAccount.userAccountID,
          );
          console.log(
            '[Create Account] Assigned Profile Picture:',
            createdAccount.imageURL,
          );

          // Navigate back to the login route (page module), 
          // with accountCreated true, so it will display the successfully
          // created account message.
          void this.router.navigate(['/login'], {
            queryParams: { accountCreated: 'true' },
          });
        },
        error: (error: HttpErrorResponse) => {
          console.error(
            '[Create Account] Request failed. No account was created.',
            error,
          );

          if (error.status === 0) {
            this.errorMessage.set(
              'The account could not be created because the backend is unavailable.',
            );
            console.error(
              '[Create Account] The frontend could not reach the backend.',
            );
          } else if (error.status === 400) {
            this.errorMessage.set(
              typeof error.error === 'string'
                ? error.error
                : 'The backend rejected the account information.',
            );
            console.error(
              '[Create Account] The backend rejected invalid account data.',
              error.error,
            );
          } else if (error.status === 409) {
            this.errorMessage.set(
              typeof error.error === 'string'
                ? error.error
                : 'That username is already in use.',
            );
            console.error(
              '[Create Account] That username is already in use.',
              error.error,
            );
          } else {
            this.errorMessage.set(
              'The account could not be created because of a server error.',
            );
            console.error(
              `[Create Account] Backend error ${error.status}.`,
              error.error,
            );
          }
        },
        complete: () => {
          console.log('[Create Account] Step 8: The HTTP request completed.');
        },
      });

    console.log(
      '[Create Account] The request was dispatched; waiting for the backend response.',
    );
  }

  // - - - - - - - - - - - -   

}
