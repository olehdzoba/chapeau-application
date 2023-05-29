using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauModel;

namespace ChapeauDAL
{
    public class TableDao : BaseDao
    {
        public List<Table> GetAllTables()
        {
            string query = "SELECT TableId, TableNumber, Status Class FROM TABLES";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        private List<Table> ReadTables(DataTable dataTable)
        {
            List<Table> tables = new List<Table>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Table table = new Table()
                {
                    TableId = (int)dr["TableId"],
                    TableNumber = (int)dr["TableNumber"],
                    Status = (TableStatus)dr["Status"]
                };

                tables.Add(table);
            }

            return tables;
        }
    }
}
