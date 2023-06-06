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
        public List<Table> GetAll()
        {
            string query = "SELECT TableId, TableNumber, Status FROM TABLES";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        public void ChangeStatusOfTheTable(Table table, TableStatus status)
        {
            string query = @"UPDATE TABLES SET Status = @newStatus WHERE TableNumber = @SelectedTableNumber";
            ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("newStatus", status.ToString()),
                new SqlParameter("SelectedTableNumber", table.TableNumber)
            });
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
                    Status = (TableStatus)Enum.Parse(typeof(TableStatus), (string)dr["Status"])
                };

                tables.Add(table);
            }

            return tables;
        }
    }
}
