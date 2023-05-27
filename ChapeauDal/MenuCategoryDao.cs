using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauDAL
{
    public class MenuCategoryDao : BaseDao
    {
        public List<MenuCategory> GetCardCategories(MenuCardType card)
        {
            string query = @"SELECT DISTINCT MENU_CATEGORIES.CategoryCode, MENU_CATEGORIES.[Name] 
                                FROM MENU_CATEGORIES
	                                JOIN MENU_ITEMS ON MENU_ITEMS.CategoryCode = MENU_CATEGORIES.CategoryCode
	                                JOIN CARD_ITEMS ON CARD_ITEMS.ItemId = MENU_ITEMS.ItemId
	                                JOIN MENU_CARDS ON MENU_CARDS.CardCode = CARD_ITEMS.CardCode
                                WHERE MENU_CARDS.[Name] = @MenuCard";


            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@MenuCard", card.ToString())
            }));
        }

        private List<MenuCategory> ReadTables(DataTable dataTable)
        {
            List<MenuCategory> menuCategories = new List<MenuCategory>();

            foreach (DataRow row in dataTable.Rows)
            {
                Enum.TryParse((string)row["Name"], out MenuCategoryType categoryType);

                MenuCategory category = new MenuCategory()
                {
                    CategoryCode = (string)row["CategoryCode"],
                    Name = categoryType.ToDisplayString(),
                    Type = categoryType
                };

                menuCategories.Add(category);
            }

            return menuCategories;
        }

    }
}
