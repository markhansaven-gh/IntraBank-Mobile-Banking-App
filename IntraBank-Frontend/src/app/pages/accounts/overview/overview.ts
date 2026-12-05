import {
  HttpClient,
  HttpErrorResponse,
  HttpHeaders,
} from '@angular/common/http';
import { Component, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { BankAccountResponse } from '../../../interfaces/accounts';

@Component({
  selector: 'app-account-overview',
  imports: [RouterLink],
  templateUrl: './overview.html',
  styleUrl: './overview.scss',
})
export class AccountOverview implements OnInit {
  bankAccounts = signal<BankAccountResponse[]>([]);
  errorMessage = signal<string | null>(null);
  isLoading = signal(true);

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
  ) {}

  ngOnInit(): void {
    this.retrieveBankAccounts();
  }

  lastFiveCharacters(bankAccountID: string): string {
    return bankAccountID.slice(-5);
  }

  signOut(): void {
    sessionStorage.clear();
    void this.router.navigate(['/login']);
  }

  private retrieveBankAccounts(): void {
    const accessToken = sessionStorage.getItem('accessToken');
    const tokenType = sessionStorage.getItem('tokenType') ?? 'Bearer';
    const customerID = sessionStorage.getItem('customerItBelongsToID');

    if (accessToken === null || customerID === null) {
      console.warn(
        '[Account Overview] Login information is missing. Redirecting to Login.',
      );
      sessionStorage.clear();
      void this.router.navigate(['/login']);
      return;
    }

    const authorizationHeaders = new HttpHeaders({
      Authorization: `${tokenType} ${accessToken}`,
    });

    console.log('[Account Overview] Requesting bank accounts.');

    this.http
      .get<BankAccountResponse[]>(
        `http://localhost:5170/api/BankAccountsForCustomer/${customerID}`,
        { headers: authorizationHeaders },
      )
      .subscribe({
        next: (bankAccounts) => {
          this.bankAccounts.set(bankAccounts);
          console.log(
            '[Account Overview] Bank accounts received.',
            bankAccounts,
          );
        },
        error: (error: HttpErrorResponse) => {
          this.isLoading.set(false);
          console.error(
            '[Account Overview] Bank-account request failed.',
            error,
          );

          if (error.status === 401 || error.status === 403) {
            sessionStorage.clear();
            void this.router.navigate(['/login']);
          } else if (error.status === 0) {
            this.errorMessage.set(
              'Bank accounts could not be loaded because the backend is unavailable.',
            );
          } else if (error.status === 404) {
            this.errorMessage.set('The customer account could not be found.');
          } else {
            this.errorMessage.set(
              'Bank accounts could not be loaded because of a server error.',
            );
          }
        },
        complete: () => {
          this.isLoading.set(false);
          console.log('[Account Overview] HTTP request completed.');
        },
      });
  }
}
