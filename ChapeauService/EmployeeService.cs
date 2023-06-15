using ChapeauDAL;
using ChapeauModel;
using BCryptTools = BCrypt.Net.BCrypt;

namespace ChapeauService
{
    public static class EmployeeService
    {
        private static EmployeeDao employeeDao = new EmployeeDao();

        public static Employee GetEmployeeByFullname(string fullname)
        {
            return employeeDao.GetEmployeeByFullname(fullname);
        }

        public static Employee GetEmployeeById (int employeeID)
        {
            return employeeDao.GetEmployeeByNumber(employeeID);
        }

       
        public static bool CheckPassword(Employee employee, string password)
        {
            return BCryptTools.Verify(password, employee.PasswordHash);
        }
    }
}
