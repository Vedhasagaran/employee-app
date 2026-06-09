import { Component, Inject, OnInit } from '@angular/core';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import {
  MatDialogRef,
  MAT_DIALOG_DATA,
  MatDialogModule,
} from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Employee } from '../../models/employee.model';
import { EmployeeService } from '../../services/employee.service';

export interface DialogData {
  mode: 'ADD' | 'EDIT';
  employee: Employee | null;
}

@Component({
  selector: 'app-create-employee',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  templateUrl: './create-employee.component.html',
  styleUrl: './create-employee.component.scss',
})
export class CreateEmployeeComponent implements OnInit {
  form: FormGroup;

  constructor(
    private readonly fb: FormBuilder,
    private readonly employeeService: EmployeeService,
    private readonly dialogRef: MatDialogRef<CreateEmployeeComponent>,
    @Inject(MAT_DIALOG_DATA) public data: DialogData,
  ) {
    this.form = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      department: ['', Validators.required],
      salary: [null, [Validators.required, Validators.min(0)]],
    });
  }

  ngOnInit() {
    if (this.data.mode === 'EDIT' && this.data.employee) {
      this.form.patchValue(this.data.employee);
    }
  }

  get isEditMode(): boolean {
    return this.data.mode === 'EDIT';
  }

  onSubmit() {
    if (this.form.invalid) return;

    if (this.isEditMode) {
      const updated: Employee = { ...this.data.employee!, ...this.form.value };
      this.employeeService
        .updateEmployee(updated.employeeId, updated)
        .subscribe(() => {
          this.dialogRef.close(true);
        });
    } else {
      this.employeeService.createEmployee(this.form.value).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onClose() {
    this.dialogRef.close(false);
  }
}
