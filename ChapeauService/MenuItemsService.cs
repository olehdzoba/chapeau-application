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

        public static List<MenuItem> GetByMenu(MenuCard menuCard)
        {
            return menuItemDao.GetByMenu(menuCard);
        }
    }
}
