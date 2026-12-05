import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  CreateCustomerRequest,
  CustomerResponse,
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
  constructor(private readonly http: HttpClient) {}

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
      '[Create Account] Step 4: Reading the Customer Name from the form.',
      { customerName: this.createAccountForm.controls.customerName.value },
    );

    const createCustomerRequest: CreateCustomerRequest = {
      name: this.createAccountForm.controls.customerName.value,
    };

    console.log(
      '[Create Account] Step 5: Created the request body.',
      createCustomerRequest,
    );
    console.log(
      '[Create Account] Step 6: Sending POST request to the backend.',
      { url: 'http://localhost:5170/api/Customers' },
    );

    this.http
      .post<CustomerResponse>(
        'http://localhost:5170/api/Customers',
        createCustomerRequest,
      )
      .subscribe({
        next: (createdCustomer) => {
          console.log(
            '[Create Account] Step 7: The backend returned a successful response.',
            createdCustomer,
          );
          console.log('[Create Account] Created Customer ID:', createdCustomer.customerID);
          console.log('[Create Account] Created Customer Name:', createdCustomer.name);
          console.log('[Create Account] Created At:', createdCustomer.timeCreated);
        },
        error: (error) => {
          console.error(
            '[Create Account] Request failed. The customer was not created.',
            error,
          );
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
