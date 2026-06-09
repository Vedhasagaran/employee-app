using EmployeeManagmentSystem.Repository.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagmentSystem.Repository.Interface
{
    public interface IEmployeeManagmentRepository
    {
        public Task<Employee> AddEmployee(Employee employee);

        public Task<Employee> GetEmployeeById(Guid employeeId);

        public Task<List<Employee>> GetAllEmployees();

        public Task<Employee> UpdateEmployee(Employee employee);

        public Task DeleteEmployee(Guid employeeId);
    }
}
