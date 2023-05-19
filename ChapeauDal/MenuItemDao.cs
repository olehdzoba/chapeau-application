using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDal;
using ChapeauModel;

namespace ChapeauDAL
{
    public class MenuItemDao : BaseDao
    {
        public List<MenuItem> GetAll()
        {
            string query = @"SELECT ItemId, [Name], MenuCard, MenuCategory, StockQuantity, [Type], Price, Vat 
                                FROM MENU_ITEMS";

            return ReadTables(ExecuteSelectQuery(query));
        }

        public List<MenuItem> GetByMenu(MenuCard card)
        {
            string query = @"SELECT ItemId, [Name], MenuCard, MenuCategory, StockQuantity, [Type], Price, Vat 
                                FROM MENU_ITEMS
                                WHERE MenuCard = @MenuCard";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@MenuCard", (int)card)
            }));
        }

        private List<MenuItem> ReadTables(DataTable dataTable)
        {
            List<MenuItem> menuItems = new List<MenuItem>();

            foreach (DataRow row in dataTable.Rows)
            {
                MenuItem drink = new MenuItem()
                {
                    ItemId = (int)row["ItemId"],
                    Name = (string)row["Name"],
                    MenuCard = (MenuCard)row["MenuCard"],
                    MenuCategory = (MenuCategory)row["MenuCategory"],
                    StockQuantity = (int)row["StockQuantity"],
                    Type = (MenuItemType)row["Type"],
                    Price = (decimal)row["Price"],
                    Vat = (double)row["VAT"],
                };
                menuItems.Add(drink);
            }

            return menuItems;
        }
    }
}
