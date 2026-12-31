import { Routes } from '@angular/router';
import { LoginComponent } from './features/login/login.component';
import { ScanComponent } from './features/scan/scan.component';
import { InvokeComponent } from './features/invoke/invoke.component';
import { MainLayout } from './features/layouts/main-layout/main-layout.component';
import { InvokeListComponent } from './features/invoke-list/invoke-list.component';
import { LedgerComponent } from './features/ledger/ledger.component';
import { AgentComponent } from './features/agent/agent.component';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    component: MainLayout,
    canActivate: [authGuard],
    children: [
      { path: 'scan', component: ScanComponent },
      { path: 'invoke/:id', component: InvokeComponent },
      { path: 'invoke-list', component: InvokeListComponent },
      { path: 'ledger', component: LedgerComponent },
      { path: 'agent', component: AgentComponent },
      { path: '', pathMatch: 'full', redirectTo: 'invoke-list' }
    ]
  },
  { path: '**', redirectTo: '' }
];
