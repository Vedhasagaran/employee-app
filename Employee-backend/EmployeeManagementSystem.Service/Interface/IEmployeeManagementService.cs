using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.Service.DTO;

namespace EmployeeManagementSystem.Service.Interface
{
    public interface IEmployeeManagementService
    {
        public Task<EmployeeDTO> AddEmployee(EmployeeDTO employee);

        public Task<EmployeeDTO> GetEmployeeById(Guid employeeId);

        public Task<List<EmployeeDTO>> GetAllEmployees();

        public Task<EmployeeDTO> UpdateEmployee(EmployeeDTO employee);

        public Task DeleteEmployee(Guid employeeId);
    }
}
