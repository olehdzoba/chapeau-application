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
        public Employee GetEmployeeByName(string name)
        {
            string query = @"SELECT EmployeeNumber, FirstName , LastName, Position, PasswordHash, IsAdmin FROM EMPLOYEES WHERE FirstName + ' ' + LastName = @name";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@name", name)
            }));
        }


        public void UpdatingThePasswords(string hashedPassword, Employee employee)
        {
            string query = @"UPDATE EMPLOYEES SET PasswordHash = @newPassword WHERE EmployeeNumber = @EmployeeId";
            ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("newPassword", hashedPassword),
                new SqlParameter("EmployeeId", employee.ID)
            });
        }

        private Employee ReadTables(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
            {
                return null; 
            }

            DataRow dr = dataTable.Rows[0]; 

            Employee employee = new Employee()
            {
                ID = (int)dr["EmployeeNumber"],
                FirstName = (string)dr["FirstName"],
                LastName = (string)dr["LastName"],
                PasswordHash = (string)dr["PasswordHash"],
                Position = (EmployeePosition)Enum.Parse(typeof(EmployeePosition), (string)dr["Position"]),
                IsAdmin = (bool)dr["IsAdmin"]
            };

            return employee;
        }
    }
}

