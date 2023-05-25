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
        public Employee GetEmployeeByName(string name)
        {
            string query = @"SELECT EmployeeNumber, FirstName , LastName, Position, PasswordSalt, PasswordHash, IsAdmin FROM EMPLOYEES WHERE FirstName = @name";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@name", name)
            }));
        }


        private Employee ReadTables(DataTable dataTable)
        {
            if(dataTable.Rows.Count == 0)
            {
                return null;
            }

            DataRow dr = dataTable.Rows[0];
            
            Employee employee = new Employee()
            {
                ID = (int)dr["EmployeeNumber"],
                FirstName = ((string)dr["FirstName"]).Trim(),
                LastName = (string)dr["LastName"],
                PasswordHash = ((string)dr["PasswordHash"]).Trim(),
                PasswordSalt = (string)dr["PasswordSalt"],
                Position = ((string)dr["Position"]).Trim(),
                IsAdmin = (bool)dr["IsAdmin"]
            };
            
            return employee;

        }
    }
}

