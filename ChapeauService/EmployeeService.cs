using ChapeauDAL;
using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCryptTools = BCrypt.Net.BCrypt;

namespace ChapeauService
{
    public class EmployeeService
    {
        private EmployeeDao employeeDao = new EmployeeDao();

        public Employee GetEmployeeByUsername(string username)
        {
            return employeeDao.GetEmployeeByName(username);
        }

        public Employee GetEmployeeByID (int employeeID)
        {
            return employeeDao.GetEmployeeByID(employeeID);
        }

        public bool CheckPassword(Employee employee, string password)
        {
            return BCryptTools.Verify(password, employee.PasswordHash);
        }
    }
}
