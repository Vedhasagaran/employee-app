import { Component, OnInit } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { MatDialog } from '@angular/material/dialog';
import { Employee } from '../../models/employee.model';
import { EmployeeService } from '../../services/employee.service';
import { CreateEmployeeComponent } from '../create-employee/create-employee.component';

@Component({
  selector: 'app-list-employee',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './list-employee.component.html',
  styleUrls: ['./list-employee.component.scss'],
})
export class ListEmployeeComponent implements OnInit {
  employees: Employee[] = [];
  showDeleteModal = false;
  selectedDeleteId: string | null = null;

  constructor(
    private readonly employeeService: EmployeeService,
    private readonly dialog: MatDialog,
  ) {}

  ngOnInit() {
    this.loadEmployees();
  }

  loadEmployees() {
    this.employeeService.getAllEmployees().subscribe((data) => {
      this.employees = data;
    });
  }

  onAdd() {
    const dialogRef = this.dialog.open(CreateEmployeeComponent, {
      width: '480px',
      data: { mode: 'ADD', employee: null },
    });
    dialogRef.afterClosed().subscribe((saved) => {
      if (saved) this.loadEmployees();
    });
  }

  onEdit(employee: Employee) {
    const dialogRef = this.dialog.open(CreateEmployeeComponent, {
      width: '480px',
      data: { mode: 'EDIT', employee },
    });
    dialogRef.afterClosed().subscribe((saved) => {
      if (saved) this.loadEmployees();
    });
  }

  onDelete(id: string) {
    this.selectedDeleteId = id;
    this.showDeleteModal = true;
  }

  confirmDelete() {
    if (!this.selectedDeleteId) return;
    this.employeeService.deleteEmployee(this.selectedDeleteId).subscribe(() => {
      this.showDeleteModal = false;
      this.selectedDeleteId = null;
      this.loadEmployees();
    });
  }

  cancelDelete() {
    this.showDeleteModal = false;
    this.selectedDeleteId = null;
  }
}
