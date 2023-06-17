using ChapeauModel;
using ChapeauDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public static class MenuService
    {
        private static MenuDao menuDao = new MenuDao();
        public static List<MenuCategory> GetCardCategories(MenuCard card)
        {
            return menuDao.GetCardCategories(card);
        }

        public static List<MenuItem> GetByCardAndCategory(MenuCard menuCard, MenuCategory menuCategory)
        {
            return menuDao.GetMenu(menuCard, menuCategory);
        }
    }
}
