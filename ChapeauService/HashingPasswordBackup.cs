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
    internal class HashingPasswordBackup
    {
        private EmployeeDao employeeDao = new EmployeeDao();
        public void HashingThePassword()
        {
            List<Employee> employees = employeeDao.GetAllEmployees();
            foreach (Employee employee in employees)
            {
                employee.PasswordHash = BCryptTools.HashPassword(employee.PasswordHash);
                employeeDao.UpdatingThePasswords(employee.PasswordHash, employee);
            }

        }

    }
}
