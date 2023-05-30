using ChapeauModel;
using System.Windows.Forms;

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

            bool isOutOfStock = menuItem.StockQuantity == 0;

            Tag = menuItem;

            lblItemName.Text = isWithinOrder ? menuItem.ShortName : menuItem.Name;
            lblPrice.Text = menuItem.Price.ToString("c2");
            lblCount.Text = initialCount.ToString();

            Width = parentWidth - 10;
            lblItemName.MaximumSize = new Size(lblPrice.Location.X, 0);

            if (comment == null || comment.Length == 0) flowContainer.Controls.Remove(lblComment);
            else lblComment.Text = CommentPrefix + comment;

            // if parent not given remove controls (increase, decrease)
            if (orderView == null || isOutOfStock)
            {
                Controls.Remove(btnDecreaseCount);
                Controls.Remove(btnIncreaseCount);
            }

            if (isOutOfStock)
            {
                Controls.Remove(lblCount);
                lblPrice.Text = "Out of stock";
            }

            // allow selecting menu item (for taking comments)
            if (isWithinOrder)
            {
                AttachClickEvent(this);
            }
        }

        public void SetUpdatedCount(int newCount)
        {
            currentCount = newCount;
            lblCount.Text = currentCount.ToString();
        }

        public void Deselect()
        {
            BackColor = SystemColors.ControlLight;
        }

        private void AttachClickEvent(Control parentControl)
        {
            parentControl.Click += (s, e) => MenuItemControl_Click(s, e);

            foreach (Control control in parentControl.Controls)
            {
                if (control is Button) continue;

                if (control.Controls.Count > 0) AttachClickEvent(control);
                else control.Click += (s, e) => MenuItemControl_Click(s, e);
            }
        }

        private void UpdateCount(int newCount)
        {
            if (newCount < 0) return;
            if (newCount > menuItem.StockQuantity)
            {
                MessageBox.Show($"Only {menuItem.StockQuantity} available in the stock!");
                return;
            }

            // if orderView is not passed the button is deleted
            if (orderView == null) throw new Exception("You forgot to pass orderView!");
            orderView.UpdateOrderedItem(menuItem, newCount > currentCount);

            SetUpdatedCount(newCount);
        }

        private void btnDecreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(currentCount - 1);
        }

        private void btnIncreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(currentCount + 1);
        }

        private void MenuItemControl_Click(object sender, EventArgs e)
        {
            BackColor = SystemColors.ActiveCaption;

            // can be triggered only within the order list (orderView must be passed)
            if (orderView == null) throw new Exception("You forgot to pass orderView!");

            orderView.TriggerSelectItem(menuItem);
        }
    }
}
