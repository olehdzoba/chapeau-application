using ChapeauDAL;
using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public class TableService
    {
        private TableDao tableDao = new TableDao();

        public List<Table> GetTables()
        {
            List<Table> tables = TableDao.GetAllTables;
            return tables;
        }
    }
}
