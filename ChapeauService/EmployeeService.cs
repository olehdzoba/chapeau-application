using ChapeauDAL;
using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public class EmployeeService
    {
        private EmployeeDao employeeDao = new EmployeeDao();

        public List<Employee> GetAllEmployees(EmployeeDao employeeDao)
        {
            List<Employee> employees = employeeDao.GetAllEmployees();
            return employees;
        }
    }
}
