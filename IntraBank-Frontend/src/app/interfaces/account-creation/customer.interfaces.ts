export interface CreateCustomerRequest {
  name: string;
}

export interface CustomerResponse {
  customerID: string;
  name: string;
  timeCreated: string;
}
