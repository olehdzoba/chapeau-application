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
            Employee employee = employeeDao.GetEmployeeByName(username);
            return employee;
        }

        public void HashingThePassword(string password, string userinput)
        {

            string hashedPassword = BCryptTools.HashPassword(password);
            string fetchedPassword = hashedPassword;

            if (BCryptTools.Verify(userinput, fetchedPassword))
            {
                Console.WriteLine($"Password {userinput} is correct!");
            }
            else
            {
                Console.WriteLine($"Password is not correct!");
            }
        }
    }
}
