using ChapeauDAL;
using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public static class TableService
    {
        private static TableDao tableDao = new TableDao();

        public static List<Table> GetTables()
        {
            List<Table> tables = tableDao.GetAll();
            return tables;
        }

        public static void ChangeTableStatus(Table table, TableStatus status)
        {
            tableDao.ChangeTableStatus(table, status);
        }

        public static async Task<int> GetTableNumberById(int tableId)
        {
            return await tableDao.GetTableNumberById(tableId);
        }
    }
}
