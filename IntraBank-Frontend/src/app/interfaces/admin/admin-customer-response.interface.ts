export interface AdminCustomerResponse {
  customerID: string;
  customerName: string;
  customerTimeCreated: string;
  userAccountID: string | null;
  userAccountLoginName: string | null;
}
