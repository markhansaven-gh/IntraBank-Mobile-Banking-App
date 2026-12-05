import { CurrencyPipe, DatePipe } from '@angular/common';
import {
  HttpClient,
  HttpErrorResponse,
  HttpHeaders,
} from '@angular/common/http';
import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AccountTransactionResponse } from '../../../interfaces/accounts';

@Component({
  selector: 'app-account-transactions',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './transactions.html',
  styleUrl: './transactions.scss',
})
export class AccountTransactions implements OnInit {
  bankAccountID = signal('');
  transactions = signal<AccountTransactionResponse[]>([]);
  errorMessage = signal<string | null>(null);
  isLoading = signal(true);

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly http: HttpClient,
  ) {}

  ngOnInit(): void {
    const bankAccountID = this.route.snapshot.paramMap.get('accountId');

    if (bankAccountID === null) {
      void this.router.navigate(['/accounts']);
      return;
    }

    this.bankAccountID.set(bankAccountID);
    this.retrieveTransactions(bankAccountID);
  }

  lastFiveCharacters(value: string): string {
    return value.slice(-5);
  }

  shortenedDescription(description: string): string {
    const maximumDescriptionLength = 40;

    return description.length > maximumDescriptionLength
      ? `${description.slice(0, maximumDescriptionLength)}...`
      : description;
  }

  signOut(): void {
    sessionStorage.clear();
    void this.router.navigate(['/login']);
  }

  private retrieveTransactions(bankAccountID: string): void {
    const accessToken = sessionStorage.getItem('accessToken');
    const tokenType = sessionStorage.getItem('tokenType') ?? 'Bearer';

    if (accessToken === null) {
      console.warn(
        '[Account Transactions] No access token was found. Redirecting to Login.',
      );
      void this.router.navigate(['/login']);
      return;
    }

    const authorizationHeaders = new HttpHeaders({
      Authorization: `${tokenType} ${accessToken}`,
    });

    console.log(
      '[Account Transactions] Requesting transactions for bank account.',
      bankAccountID,
    );

    this.http
      .get<AccountTransactionResponse[]>(
        `http://localhost:5170/api/TransactionsForBankAccount/${bankAccountID}`,
        { headers: authorizationHeaders },
      )
      .subscribe({
        next: (transactions) => {
          this.transactions.set(transactions);
          console.log(
            '[Account Transactions] Transactions received.',
            transactions,
          );
        },
        error: (error: HttpErrorResponse) => {
          this.isLoading.set(false);
          console.error(
            '[Account Transactions] Transaction request failed.',
            error,
          );

          if (error.status === 401 || error.status === 403) {
            sessionStorage.clear();
            void this.router.navigate(['/login']);
          } else if (error.status === 0) {
            this.errorMessage.set(
              'Transactions could not be loaded because the backend is unavailable.',
            );
          } else if (error.status === 404) {
            this.errorMessage.set('The bank account could not be found.');
          } else {
            this.errorMessage.set(
              'Transactions could not be loaded because of a server error.',
            );
          }
        },
        complete: () => {
          this.isLoading.set(false);
          console.log('[Account Transactions] HTTP request completed.');
        },
      });
  }
}
