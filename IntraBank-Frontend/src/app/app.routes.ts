import { Routes } from '@angular/router';

import { Admin } from './pages/admin/admin';
import { AccountOverview } from './pages/accounts/overview/overview';
import { AccountTransactions } from './pages/accounts/transactions/transactions';
import { CreateAccount } from './pages/user/create/create';
import { Login } from './pages/user/login/login';
import { ViewProfile } from './pages/user/viewprofile/viewprofile';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'create-account', component: CreateAccount },
  { path: 'profile', component: ViewProfile },
  { path: 'admin', component: Admin },
  { path: 'accounts', component: AccountOverview },
  { path: 'accounts/:accountId/transactions', component: AccountTransactions },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' },
];
