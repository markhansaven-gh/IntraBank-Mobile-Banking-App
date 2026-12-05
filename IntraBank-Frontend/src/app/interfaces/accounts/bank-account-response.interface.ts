export interface BankAccountResponse {
  bankAccountID:          string;
  customerItBelongsToID:  string;
  bankAccountType:        'Checking' | 'Savings';
  timeCreated:            string;
}
