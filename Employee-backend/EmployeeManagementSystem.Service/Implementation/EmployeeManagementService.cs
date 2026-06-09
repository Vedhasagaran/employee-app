using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.Service.DTO;
using EmployeeManagementSystem.Service.Interface;
using EmployeeManagmentSystem.Repository.Interface;
using EmployeeManagmentSystem.Repository.Entity;

namespace EmployeeManagementSystem.Service.Implementation
{
    public class EmployeeManagementService : IEmployeeManagementService
    {
        private readonly IEmployeeManagmentRepository _employeeManagmentRepository;

        public EmployeeManagementService(IEmployeeManagmentRepository employeeManagmentRepository)
        {
            _employeeManagmentRepository = employeeManagmentRepository;
        }

        public async Task<EmployeeDTO> AddEmployee(EmployeeDTO employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            var employeeEntity = new Employee
            {
                EmployeeId = Guid.NewGuid(),
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };

            var addedEmployee = await _employeeManagmentRepository.AddEmployee(employeeEntity);
            return new EmployeeDTO
            {
                EmployeeId = addedEmployee.EmployeeId,
                Name = addedEmployee.Name,
                Email = addedEmployee.Email,
                Department = addedEmployee.Department,
                Salary = addedEmployee.Salary
            };
        }

        public async Task<List<EmployeeDTO>> GetAllEmployees()
        {
            var employees = await _employeeManagmentRepository.GetAllEmployees();
            return employees.Select(e => new EmployeeDTO
            {
                EmployeeId = e.EmployeeId,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            }).ToList();
        }

        public async Task<EmployeeDTO> GetEmployeeById(Guid employeeId)
        {
            var employee = await _employeeManagmentRepository.GetEmployeeById(employeeId);
            return new EmployeeDTO
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }

        public async Task<EmployeeDTO> UpdateEmployee(EmployeeDTO employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }
            var employeeEntity = new Employee
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
            var updatedEmployee = await _employeeManagmentRepository.UpdateEmployee(employeeEntity);
            return new EmployeeDTO
            {
                EmployeeId = updatedEmployee.EmployeeId,
                Name = updatedEmployee.Name,
                Email = updatedEmployee.Email,
                Department = updatedEmployee.Department,
                Salary = updatedEmployee.Salary
            };
        }

        public Task DeleteEmployee(Guid employeeId)
        {
            return _employeeManagmentRepository.DeleteEmployee(employeeId);
        }
    }
}