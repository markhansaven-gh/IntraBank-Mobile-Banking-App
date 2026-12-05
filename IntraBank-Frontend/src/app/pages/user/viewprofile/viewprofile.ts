import {
  HttpClient,
  HttpErrorResponse,
  HttpHeaders,
} from '@angular/common/http';
import { Component, computed, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { RetrieveUserProfileResponse } from '../../../interfaces/profile';

@Component({
  selector: 'app-view-profile',
  imports: [RouterLink],
  templateUrl: './viewprofile.html',
  styleUrl: './viewprofile.scss',
})
export class ViewProfile implements OnInit {
  userProfile = signal<RetrieveUserProfileResponse | null>(null);
  errorMessage = signal<string | null>(null);
  isLoading = signal(true);

  profileImageURL = computed(() => {
    const imageURL = this.userProfile()?.imageURL;

    return imageURL
      ? `http://localhost:5170${imageURL}`
      : '';
  });

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
  ) {}

  ngOnInit(): void {
    this.retrieveUserProfile();
  }

  private retrieveUserProfile(): void {
    const accessToken = sessionStorage.getItem('accessToken');
    const tokenType = sessionStorage.getItem('tokenType') ?? 'Bearer';

    if (accessToken === null) {
      console.warn(
        '[View Profile] No access token was found. Redirecting to Login.',
      );
      void this.router.navigate(['/login']);
      return;
    }

    const authorizationHeaders = new HttpHeaders({
      Authorization: `${tokenType} ${accessToken}`,
    });

    console.log('[View Profile] Requesting the user profile.');

    this.http
      .get<RetrieveUserProfileResponse>(
        'http://localhost:5170/api/retrieve-user-profile',
        { headers: authorizationHeaders },
      )
      .subscribe({
        next: (userProfile) => {
          this.userProfile.set(userProfile);
          console.log('[View Profile] User profile received.', userProfile);
        },
        error: (error: HttpErrorResponse) => {
          this.isLoading.set(false);
          console.error('[View Profile] Profile request failed.', error);

          if (error.status === 401 || error.status === 403) {
            sessionStorage.clear();
            void this.router.navigate(['/login']);
          } else if (error.status === 0) {
            this.errorMessage.set(
              'The profile could not be loaded because the backend is unavailable.',
            );
          } else if (error.status === 404) {
            this.errorMessage.set('The user profile could not be found.');
          } else {
            this.errorMessage.set(
              'The profile could not be loaded because of a server error.',
            );
          }
        },
        complete: () => {
          this.isLoading.set(false);
          console.log('[View Profile] HTTP request completed.');
        },
      });
  }
}
