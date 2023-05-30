using ChapeauModel;
using ChapeauDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public static class MenuCategoryService
    {
        private static MenuCategoryDao menuCategoryDao = new MenuCategoryDao();
        public static List<MenuCategoryType> GetCardCategories(MenuCardType card)
        {
            return menuCategoryDao.GetCardCategories(card);
        }
    }
}
