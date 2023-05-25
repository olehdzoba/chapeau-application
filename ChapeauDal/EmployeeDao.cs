using ChapeauDal;
using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauDAL
{
    public class EmployeeDao : BaseDao
    {
        public List<Employee> GetAllEmployees()
        {
            string query = @"SELECT EmployeeNumber, FirstName, LastName, PasswordHash FROM EMPLOYEES";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }


        private List<Employee> ReadTables(DataTable dataTable)
        {
            List<Employee> employees = new List<Employee>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Employee employee = new Employee()
                {
                    ID = (int)dr["EmployeeNumber"],
                    FirstName = (string)dr["FirstName"],
                    LastName = (string)dr["LastName"],
                    Password = (string)dr["PasswordHash"]
                };

                employees.Add(employee);
            }

            return employees;
        }
    }
}

