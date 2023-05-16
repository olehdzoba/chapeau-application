using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class MenuItemsList : UserControl
    {
        public MenuItemsList(List<MenuItem> menuItems)
        {
            InitializeComponent();
            LoadItems(menuItems);
        }

        private void LoadItems(List<MenuItem> menuItems)
        {
            foreach (MenuItem item in menuItems)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    item.Name,
                    item.MenuCard.ToString(),
                    item.MenuCategory.ToString(),
                    item.Price.ToString("f2")
                });

                li.Tag = item;
                listMenuItems.Items.Add(li);
            }       
        }
    }
}
