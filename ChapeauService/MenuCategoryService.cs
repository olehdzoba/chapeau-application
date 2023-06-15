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
        private static MenuDao menuDao = new MenuDao();
        public static List<MenuCategoryType> GetCardCategories(MenuCardType card)
        {
            return menuDao.GetCardCategories(card);
        }
    }
}
