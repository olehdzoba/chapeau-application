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

        public Employee GetEmployeeByUsername(string username)
        {
            Employee employee = employeeDao.GetEmployeeByName(username);
            return employee;
        }

        public Employee GetEmployeeByID (int employeeID)
        {
            Employee employee = employeeDao.GetEmployeeByID(employeeID);
            return employee;
        }
    }
}
