using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagmentSystem.Repository.Interface;
using EmployeeManagmentSystem.Repository.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagmentSystem.Repository.Implemenation
{
    public class EmployeeManagementRepository : IEmployeeManagmentRepository
    {
        private readonly AppDbContext.AppDbContext _appDbContext;
        public EmployeeManagementRepository(AppDbContext.AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        
        public async Task<Employee> AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }
            await _appDbContext.Employees.AddAsync(employee);
            await _appDbContext.SaveChangesAsync();
            return employee;
        }

        public async Task DeleteEmployee(Guid employeeId)
        {
            var employee = _appDbContext.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");
            }
            _appDbContext.Employees.Remove(employee);
            await _appDbContext.SaveChangesAsync();
        }

        public Task<List<Employee>> GetAllEmployees()
        {
            return _appDbContext.Employees.ToListAsync();
        }

        public Task<Employee> GetEmployeeById(Guid employeeId)
        {
            var employee = _appDbContext.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");
            }
            return Task.FromResult(employee);
        }

        public async Task<Employee> UpdateEmployee(Employee employee)
        {
            var existingEmployee = _appDbContext.Employees.FirstOrDefault(e => e.EmployeeId == employee.EmployeeId);
            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {employee.EmployeeId} not found.");
            }
            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;
            _appDbContext.Employees.Update(existingEmployee);
            await _appDbContext.SaveChangesAsync();
            return existingEmployee;
        }
    }
}

