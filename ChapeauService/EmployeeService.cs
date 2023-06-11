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
    public static class EmployeeService
    {
        private static EmployeeDao employeeDao = new EmployeeDao();

        public static Employee GetEmployeeByFullName(string fullname)
        {
            return employeeDao.GetEmployeeByFullName(fullname);
        }

        public static bool CheckPassword(Employee employee, string password)
        {
            return BCryptTools.Verify(password, employee.PasswordHash);
        }

        
    }
}
