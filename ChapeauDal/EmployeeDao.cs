using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChapeauDAL
{
    public class EmployeeDao : BaseDao
    {
        public Employee GetEmployeeByFullname(string fullname)
        {
            string query = @"SELECT EmployeeNumber, FirstName, LastName, Position, PasswordHash FROM EMPLOYEES 
                                WHERE FirstName + ' ' + LastName = @Fullname";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@Fullname", fullname)
            }));
        }

        private Employee ReadTables(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0) return null;

            DataRow row = dataTable.Rows[0];

            Enum.TryParse((string)row["Position"], out EmployeePosition employeePosition);

            Employee employee = new Employee()
            {
                EmployeeNumber = (int)row["EmployeeNumber"],
                FirstName = (string)row["FirstName"],
                LastName = (string)row["LastName"],
                PasswordHash = (string)row["PasswordHash"],
                Position = employeePosition,
            };

            return employee;
        }

        public Employee GetEmployeeByNumber(int employeeNumber)
        {
            string query = @"SELECT EmployeeNumber, FirstName, LastName, Position, PasswordHash FROM EMPLOYEES 
                                WHERE EmployeeNumber = @EmployeeNumber";

            SqlParameter parameter = new SqlParameter("@EmployeeNumber", employeeNumber);
            DataTable dataTable = ExecuteSelectQuery(query, parameter);

            return ReadTables(dataTable);
        }
    }
}

