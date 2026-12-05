export interface CreateUserAccountRequest {
  userAccountLoginName: string;
  passwordStringNotHashed: string;
}

export interface UserAccountResponse {
  userAccountID: string;
  customerItBelongsToID: string;
  userAccountLoginName: string;
}
