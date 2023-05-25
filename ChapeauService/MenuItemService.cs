using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDAL;
using ChapeauModel;

namespace ChapeauService
{
    public static class MenuItemService
    {
        private static MenuItemDao menuItemDao = new MenuItemDao();

        public static List<MenuItem> GetByCardAndCategory(MenuCardType menuCard, MenuCategoryType menuCategory)
        {
            return menuItemDao.GetByCardAndCategory(menuCard, menuCategory);
        }
    }
}
