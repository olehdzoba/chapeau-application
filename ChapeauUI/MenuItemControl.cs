using ChapeauModel;

namespace ChapeauUI
{
    public partial class MenuItemControl : UserControl
    {
        const string CommentPrefix = "      - ";

        private MenuItem menuItem;
        public int currentCount;
        private OrderView? orderView;

        public MenuItemControl(
            MenuItem menuItem,
            int initialCount,
            string comment,
            int parentWidth,
            bool isWithinOrder,
            OrderView? orderView = null)
        {
            InitializeComponent();
            this.orderView = orderView;
            this.menuItem = menuItem;
            this.currentCount = initialCount;

            lblItemName.Text = isWithinOrder && menuItem.ShortName != null ? menuItem.ShortName : menuItem.Name;
            lblPrice.Text = menuItem.Price.ToString("c2");
            lblCount.Text = initialCount.ToString();
            
            Width = parentWidth;
            lblItemName.MaximumSize = new Size(lblPrice.Location.X, 0);

            if (comment == null || comment.Length == 0) flowContainer.Controls.Remove(lblComment);
            else lblComment.Text = CommentPrefix + comment;

            // if parent not given remove controls (increase, decrease)
            if (orderView == null)
            {
                Controls.Remove(btnDecreaseCount);
                Controls.Remove(btnIncreaseCount);
            }

            // isWithinOrder

        }

        private void UpdateCount(int newCount)
        {
            if (newCount < 0) return;

            // if orderView is not passed the button is deleted
            if (orderView == null) throw new Exception("You forgot to pass orderView!");
            orderView.UpdateOrderedItem(menuItem, newCount > currentCount);
            
            currentCount = newCount;
            lblCount.Text = currentCount.ToString();
        }

        private void btnDecreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(currentCount - 1);
        }

        private void btnIncreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(currentCount + 1);
        }
    }
}
