using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ChapeauModel;

namespace ChapeauDAL
{
    public class MenuItemDao : BaseDao
    {
        public List<MenuItem> GetByCardAndCategory(MenuCardType card, MenuCategoryType category)
        {
            string query = @"SELECT MENU_ITEMS.ItemId, MENU_ITEMS.[Name], ShortName, StockQuantity, [Type], Price, Vat, MENU_CATEGORIES.[Name] AS MenuCategory 
                                FROM MENU_ITEMS
                                    JOIN MENU_CATEGORIES ON MENU_CATEGORIES.CategoryCode = MENU_ITEMS.CategoryCode
		                            JOIN CARD_ITEMS ON CARD_ITEMS.ItemId = MENU_ITEMS.ItemId
		                            JOIN MENU_CARDS ON CARD_ITEMS.CardCode = MENU_CARDS.CardCode
	                            WHERE MENU_CARDS.[Name] = @MenuCard AND MENU_CATEGORIES.[Name] = @MenuCategory
	                            ORDER BY MENU_CATEGORIES.NumericOrder, MENU_ITEMS.ItemId;";

            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@MenuCard", card.ToString()),
                new SqlParameter("@MenuCategory", category.ToString())
            }));
        }

        private List<MenuItem> ReadTables(DataTable dataTable)
        {
            List<MenuItem> menuItems = new List<MenuItem>();

            foreach (DataRow row in dataTable.Rows)
            {
                Enum.TryParse((string)row["MenuCategory"], out MenuCategoryType menuCategory);
                Enum.TryParse((string)row["Type"], out MenuItemType type);

                MenuItem item = new MenuItem()
                {
                    ItemId = (int)row["ItemId"],
                    Name = (string)row["Name"],
                    ShortName = DBNull.Value.Equals(row["ShortName"]) ? null : (string)row["ShortName"],
                    StockQuantity = (int)row["StockQuantity"],
                    Type = type,
                    Price = (decimal)row["Price"],
                    Vat = (double)row["VAT"],
                    MenuCategoryType = menuCategory,
                };

                menuItems.Add(item);
            }

            return menuItems;
        }

        public MenuItem GetMenuItemById(int menuItemId)
        {
            string query = "SELECT * FROM MENU_ITEMS WHERE ItemId = @ItemId";
            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter("@ItemId", menuItemId));

            if (dataTable.Rows.Count == 0)
            {
                return null; // MenuItem not found
            }

            DataRow row = dataTable.Rows[0];

            //Enum.TryParse((string)row["MenuCategory"], out MenuCategoryType menuCategory);
            Enum.TryParse((string)row["Type"], out MenuItemType type);

            MenuItem menuItem = new MenuItem()
            {
                ItemId = (int)row["ItemId"],
                Name = (string)row["Name"],
                StockQuantity = (int)row["StockQuantity"],
                Type = type,
                Price = (decimal)row["Price"],
                Vat = (double)row["VAT"],
                //MenuCategoryType = menuCategory
            };

            return menuItem;
        }
    }
}
