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

        public Employee GetEmployeeByID(int employeeId)
        {
            string query = @"SELECT EmployeeNumber, FirstName, LastName, Position, PasswordHash, IsAdmin FROM EMPLOYEES WHERE EmployeeNumber = @employeeId";

            SqlParameter parameter = new SqlParameter("@employeeId", employeeId);
            DataTable dataTable = ExecuteSelectQuery(query, parameter);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                Employee employee = new Employee
                {
                    ID = Convert.ToInt32(row["EmployeeNumber"]),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    PasswordHash = (string)row["PasswordHash"],
                    Position = (EmployeePosition)Enum.Parse(typeof(EmployeePosition), (string)row["Position"]),
                    IsAdmin = (bool)row["IsAdmin"]
                };

                return employee;
            }

            return null; // Employee not found
        }
    }
}

