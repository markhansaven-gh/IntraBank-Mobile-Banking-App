import { CurrencyPipe, DatePipe } from '@angular/common';
import {
  HttpClient,
  HttpErrorResponse,
} from '@angular/common/http';
import { Component, OnInit, signal } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import {
  AdminCustomerResponse,
  CreateBankAccountRequest,
  CreateTransactionRequest,
} from '../../interfaces/admin';
import {
  AccountTransactionResponse,
  BankAccountResponse,
} from '../../interfaces/accounts';

@Component({
  selector: 'app-admin',
  imports: [CurrencyPipe, DatePipe, ReactiveFormsModule, RouterLink],
  templateUrl: './admin.html',
  styleUrl: './admin.scss',
})
export class Admin implements OnInit {
  customers = signal<AdminCustomerResponse[]>([]);
  selectedCustomer = signal<AdminCustomerResponse | null>(null);
  bankAccounts = signal<BankAccountResponse[]>([]);
  selectedBankAccountID = signal<string | null>(null);
  transactions = signal<AccountTransactionResponse[]>([]);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  isLoadingCustomers = signal(true);
  isLoadingAccounts = signal(false);
  isLoadingTransactions = signal(false);

  customerControl = new FormControl('', { nonNullable: true });

  bankAccountForm = new FormGroup({
    bankAccountType: new FormControl<'Checking' | 'Savings'>('Checking', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  transactionForm = new FormGroup({
    bankAccountID: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    amount: new FormControl<number | null>(null, {
      validators: [Validators.required],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3)],
    }),
    trackingNumber: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(8)],
    }),
  });

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
  ) {}

  ngOnInit(): void {
    this.retrieveCustomers();
  }

  selectCustomer(): void {
    const customer = this.customers().find(
      (item) => item.customerID === this.customerControl.value,
    );

    this.selectedCustomer.set(customer ?? null);
    this.bankAccounts.set([]);
    this.transactions.set([]);
    this.selectedBankAccountID.set(null);
    this.transactionForm.controls.bankAccountID.setValue('');
    this.clearMessages();

    if (customer !== undefined) {
      this.retrieveBankAccounts(customer.customerID);
    }
  }

  createBankAccount(): void {
    const customer = this.selectedCustomer();

    if (customer === null || this.bankAccountForm.invalid) {
      this.bankAccountForm.markAllAsTouched();
      return;
    }

    const request: CreateBankAccountRequest = {
      bankAccountType: this.bankAccountForm.controls.bankAccountType.value,
    };

    this.clearMessages();
    this.http
      .post<BankAccountResponse>(
        `http://localhost:5170/api/BankAccount/${customer.customerID}`,
        request,
      )
      .subscribe({
        next: (bankAccount) => {
          this.bankAccounts.update((accounts) => [...accounts, bankAccount]);
          this.successMessage.set('The bank account was created.');
        },
        error: (error: HttpErrorResponse) =>
          this.handleError(error, 'The bank account could not be created.'),
      });
  }

  removeBankAccount(bankAccountID: string): void {
    this.clearMessages();
    this.http
      .delete<BankAccountResponse>(
        `http://localhost:5170/api/BankAccount/${bankAccountID}`,
      )
      .subscribe({
        next: () => {
          this.bankAccounts.update((accounts) =>
            accounts.filter(
              (account) => account.bankAccountID !== bankAccountID,
            ),
          );

          if (this.selectedBankAccountID() === bankAccountID) {
            this.selectedBankAccountID.set(null);
            this.transactions.set([]);
            this.transactionForm.controls.bankAccountID.setValue('');
          }

          this.successMessage.set('The bank account was removed.');
        },
        error: (error: HttpErrorResponse) =>
          this.handleError(
            error,
            'The bank account could not be removed. Remove its transactions first.',
          ),
      });
  }

  selectBankAccount(): void {
    const bankAccountID = this.transactionForm.controls.bankAccountID.value;
    this.transactions.set([]);
    this.selectedBankAccountID.set(bankAccountID || null);
    this.clearMessages();

    if (bankAccountID !== '') {
      this.retrieveTransactions(bankAccountID);
    }
  }

  generateTrackingNumber(): void {
    const trackingNumber = `TRX-${crypto.randomUUID().toUpperCase()}`;
    this.transactionForm.controls.trackingNumber.setValue(trackingNumber);
    this.transactionForm.controls.trackingNumber.markAsTouched();
  }

  createTransaction(): void {
    if (this.transactionForm.invalid) {
      this.transactionForm.markAllAsTouched();
      return;
    }

    const bankAccountID = this.transactionForm.controls.bankAccountID.value;
    const amount = this.transactionForm.controls.amount.value;

    if (amount === null) {
      return;
    }

    const request: CreateTransactionRequest = {
      amount,
      description: this.transactionForm.controls.description.value,
      trackingNumber: this.transactionForm.controls.trackingNumber.value,
    };

    this.clearMessages();
    this.http
      .post<AccountTransactionResponse>(
        `http://localhost:5170/api/AccountTransaction/${bankAccountID}`,
        request,
      )
      .subscribe({
        next: (transaction) => {
          this.transactions.update((transactions) => [
            ...transactions,
            transaction,
          ]);
          this.transactionForm.patchValue({
            amount: null,
            description: '',
            trackingNumber: '',
          });
          this.successMessage.set('The transaction was created.');
        },
        error: (error: HttpErrorResponse) =>
          this.handleError(error, 'The transaction could not be created.'),
      });
  }

  removeTransaction(accountTransactionID: string): void {
    this.clearMessages();
    this.http
      .delete<AccountTransactionResponse>(
        `http://localhost:5170/api/AccountTransaction/${accountTransactionID}`,
      )
      .subscribe({
        next: () => {
          this.transactions.update((transactions) =>
            transactions.filter(
              (transaction) =>
                transaction.accountTransactionID !== accountTransactionID,
            ),
          );
          this.successMessage.set('The transaction was removed.');
        },
        error: (error: HttpErrorResponse) =>
          this.handleError(error, 'The transaction could not be removed.'),
      });
  }

  signOut(): void {
    sessionStorage.clear();
    void this.router.navigate(['/login']);
  }

  private retrieveCustomers(): void {
    this.http
      .get<AdminCustomerResponse[]>(
        'http://localhost:5170/api/admin/customers',
      )
      .subscribe({
        next: (customers) => this.customers.set(customers),
        error: (error: HttpErrorResponse) => {
          this.isLoadingCustomers.set(false);
          this.handleError(error, 'The customers could not be loaded.');
        },
        complete: () => this.isLoadingCustomers.set(false),
      });
  }

  private retrieveBankAccounts(customerID: string): void {
    this.isLoadingAccounts.set(true);
    this.http
      .get<BankAccountResponse[]>(
        `http://localhost:5170/api/admin/customers/${customerID}/bank-accounts`,
      )
      .subscribe({
        next: (bankAccounts) => this.bankAccounts.set(bankAccounts),
        error: (error: HttpErrorResponse) => {
          this.isLoadingAccounts.set(false);
          this.handleError(error, 'The bank accounts could not be loaded.');
        },
        complete: () => this.isLoadingAccounts.set(false),
      });
  }

  private retrieveTransactions(bankAccountID: string): void {
    this.isLoadingTransactions.set(true);
    this.http
      .get<AccountTransactionResponse[]>(
        `http://localhost:5170/api/admin/bank-accounts/${bankAccountID}/transactions`,
      )
      .subscribe({
        next: (transactions) => this.transactions.set(transactions),
        error: (error: HttpErrorResponse) => {
          this.isLoadingTransactions.set(false);
          this.handleError(error, 'The transactions could not be loaded.');
        },
        complete: () => this.isLoadingTransactions.set(false),
      });
  }

  private handleError(error: HttpErrorResponse, fallbackMessage: string): void {
    console.error('[Admin]', error);

    const backendMessage =
      typeof error.error === 'string'
        ? error.error
        : (error.error?.message as string | undefined);

    this.errorMessage.set(backendMessage ?? fallbackMessage);
  }

  private clearMessages(): void {
    this.errorMessage.set(null);
    this.successMessage.set(null);
  }
}
