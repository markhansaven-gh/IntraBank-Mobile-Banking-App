export interface CreateUserAccountRequest {
  customerName: string;
  userAccountLoginName: string;
  passwordStringNotHashed: string;
}
