export interface AccountTransactionResponse {
  accountTransactionID: string;
  bankAccountItBelongsToID: string;
  amount: number;
  timeItHappened: string;
  description: string;
  trackingNumber: string;
}
