using ChapeauModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChapeauUI
{
    public partial class MenuCategoryButtonControl : UserControl
    {
        const int ButtonMargin = 5;

        private OrderView orderView;
        private MenuCardType menuCard;
        private MenuCategoryType menuCategory;

        public MenuCategoryButtonControl(
            OrderView orderView,
            MenuCardType menuCard,
            MenuCategoryType menuCategory,
            int parentWidth,
            int parentHeight,
            int categoriesCount,
            bool isLast)
        {
            InitializeComponent();

            this.orderView = orderView;
            this.menuCard = menuCard;
            this.menuCategory = menuCategory;

            int totalButtonsMargin = (categoriesCount - 1) * ButtonMargin;
            int categoryButtonWidth = (parentWidth - totalButtonsMargin) / categoriesCount;
            int padding = isLast ? 0 : ButtonMargin;

            btnCategory.Text = menuCategory.ToDisplayString();
            btnCategory.Width = categoryButtonWidth - 2;
            btnCategory.Height = parentHeight - 2;
            btnCategory.Margin = new Padding(0, 0, padding, 0);
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            orderView.LoadMenu(menuCard, menuCategory);
        }
    }
}
