export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  userAccountID: string;
  customerItBelongsToID: string;
  userAccountLoginName: string;
}
