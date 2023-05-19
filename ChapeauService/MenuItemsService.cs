using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDAL;
using ChapeauModel;

namespace ChapeauService
{
    public static class MenuItemsService
    {
        private static MenuItemDao menuItemDao = new MenuItemDao();
        private static Dictionary<MenuCard, List<MenuItem>> cachedMenu = new Dictionary<MenuCard, List<MenuItem>>();

        public static List<MenuItem> GetAll()
        {
            return menuItemDao.GetAll();
        }

        public static List<MenuItem> GetByMenu(MenuCard menuCard)
        {
            List<MenuItem> menuItems;
            if (cachedMenu.ContainsKey(menuCard))
            {
                menuItems = cachedMenu[menuCard];
            }
            else
            {
                menuItems = menuItemDao.GetByMenu(menuCard);
                cachedMenu.Add(menuCard, menuItems);
            }

            return menuItems;
        }
    }
}
