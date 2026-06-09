import { environment } from '../../environment/environment';

const baseUrl = environment.apiUrl;

export const ApiConfig = {
  employee: {
    getAll: `${baseUrl}/EmployeeManagement`,
    getById: (id: string) => `${baseUrl}/EmployeeManagement/${id}`,
    create: `${baseUrl}/EmployeeManagement`,
    update: (id: string) => `${baseUrl}/EmployeeManagement/${id}`,
    delete: (id: string) => `${baseUrl}/EmployeeManagement/${id}`,
  },
};
