import { Routes } from '@angular/router';
import { LayoutComponent } from './layout/layout.component';
import { EmployeeComponent } from './employee/employee.component';
import { ListEmployeeComponent } from './employee/list-employee/list-employee.component';
import { DetailEmployeeComponent } from './employee/detail-employee/detail-employee.component';

export const routes: Routes = [
  { path: '', redirectTo: 'employees', pathMatch: 'full' },
  {
    path: '',
    component: LayoutComponent,
    children: [
      {
        path: 'employees',
        component: EmployeeComponent,
        children: [
          { path: '', redirectTo: 'list', pathMatch: 'full' },
          { path: 'list', component: ListEmployeeComponent },
          { path: 'detail/:id', component: DetailEmployeeComponent },
        ],
      },
    ],
  },
];
