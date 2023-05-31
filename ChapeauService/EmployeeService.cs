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

        public void HashingThePassword()
        {
            //List<Employee> employees = employeeDao.GetAllEmployees();
            //foreach (Employee employee in employees)
            //{
            //    employee.PasswordHash = BCryptTools.HashPassword(employee.PasswordHash);
            //    employeeDao.UpdatingThePasswords(employee.PasswordHash, employee);
            //}
            
        }

        public bool CheckingThePassword(Employee employee, string password)
        {
            if (BCryptTools.Verify(password, employee.PasswordHash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
