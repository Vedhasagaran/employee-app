import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ApiConfig } from '../ApiConfig/api.config';
import { Observable } from 'rxjs/internal/Observable';
import { Employee } from '../models/employee.model';

@Injectable({
  providedIn: 'root',
})
export class EmployeeService {
  constructor(private readonly http: HttpClient) {}

  getAllEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(ApiConfig.employee.getAll);
  }

  getEmployeeById(id: string): Observable<Employee> {
    return this.http.get<Employee>(ApiConfig.employee.getById(id));
  }

  createEmployee(employee: Employee): Observable<Employee> {
    return this.http.post<Employee>(ApiConfig.employee.create, employee);
  }

  updateEmployee(id: string, employee: Employee): Observable<Employee> {
    return this.http.put<Employee>(ApiConfig.employee.update(id), employee);
  }

  deleteEmployee(id: string): Observable<Employee> {
    return this.http.delete<Employee>(ApiConfig.employee.delete(id));
  }
}
