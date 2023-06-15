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
    public class MenuDao : BaseDao
    {
        public List<MenuItem> GetMenu(MenuCardType card, MenuCategoryType category)
        {
            string query = @"SELECT MENU_ITEMS.ItemId, MENU_ITEMS.Name, ShortName, StockQuantity, Type, Price, MENU_CATEGORIES.[Name] AS MenuCategory 
                                FROM MENU_ITEMS
                                    JOIN MENU_CATEGORIES ON MENU_CATEGORIES.CategoryCode = MENU_ITEMS.CategoryCode
		                            JOIN CARD_ITEMS ON CARD_ITEMS.ItemId = MENU_ITEMS.ItemId
		                            JOIN MENU_CARDS ON CARD_ITEMS.CardCode = MENU_CARDS.CardCode
	                            WHERE MENU_CARDS.Name = @MenuCard AND MENU_CATEGORIES.Name = @MenuCategory
	                            ORDER BY MENU_CATEGORIES.NumericOrder, MENU_ITEMS.ItemId;";

            return ReadMenuItems(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@MenuCard", card.ToString()),
                new SqlParameter("@MenuCategory", category.ToString())
            }));
        }

        public List<MenuCategoryType> GetCardCategories(MenuCardType card)
        {
            string query = @"SELECT DISTINCT MENU_CATEGORIES.CategoryCode, MENU_CATEGORIES.Name 
                                FROM MENU_CATEGORIES
	                                JOIN MENU_ITEMS ON MENU_ITEMS.CategoryCode = MENU_CATEGORIES.CategoryCode
	                                JOIN CARD_ITEMS ON CARD_ITEMS.ItemId = MENU_ITEMS.ItemId
	                                JOIN MENU_CARDS ON MENU_CARDS.CardCode = CARD_ITEMS.CardCode
                                WHERE MENU_CARDS.Name = @MenuCard";

            return ReadCategories(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@MenuCard", card.ToString())
            }));
        }

        public MenuItem ReadMenuItem(DataRow row)
        {
            Enum.TryParse((string)row["Type"], out MenuItemType type);

            return new MenuItem()
            {
                ItemId = (int)row["ItemId"],
                Name = (string)row["Name"],
                ShortName = DBNull.Value.Equals(row["ShortName"]) ? null : (string)row["ShortName"],
                StockQuantity = (int)row["StockQuantity"],
                Type = type,
                Price = (decimal)row["Price"],
            };
        }

        private List<MenuItem> ReadMenuItems(DataTable dataTable)
        {
            List<MenuItem> menuItems = new List<MenuItem>();

            foreach (DataRow row in dataTable.Rows)
            {
                MenuItem menuItem = ReadMenuItem(row);
                menuItems.Add(menuItem);
            }

            return menuItems;
        }

        private List<MenuCategoryType> ReadCategories(DataTable dataTable)
        {
            List<MenuCategoryType> menuCategories = new List<MenuCategoryType>();

            foreach (DataRow row in dataTable.Rows)
            {
                Enum.TryParse((string)row["Name"], out MenuCategoryType categoryType);
                menuCategories.Add(categoryType);
            }

            return menuCategories;
        }


    }
}
