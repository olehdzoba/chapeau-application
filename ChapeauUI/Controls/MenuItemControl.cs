using ChapeauModel;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ChapeauUI
{
    public partial class MenuItemControl : UserControl
    {
        const string CommentPrefix = "      - ";

        private OrderView orderView;
        private bool isWithinOrder;

        public int CurrentCount { get; private set; }

        public string Comment { get; private set; }

        public MenuItem MenuItem { get; private set; }

        public MenuItemControl(
            OrderView orderView,
            MenuItem menuItem,
            int initialCount,
            string comment,
            bool isWithinOrder
        )
        {
            InitializeComponent();
            this.orderView = orderView;
            this.isWithinOrder = isWithinOrder;
            
            CurrentCount = initialCount;
            Comment = comment;
            this.MenuItem = menuItem;
        }

        private void MenuItemControl_Load(object sender, EventArgs e)
        {
            SetWidth();
            SetMenuItemDetails();
            HandleComment();
            HandleOutOfStock();

            // allow selecting this menu item (to make comments)
            if (isWithinOrder) AttachClickEvent(this);
        }

        public void SetUpdatedCount(int newCount)
        {
            CurrentCount = newCount;
            lblCount.Text = CurrentCount.ToString();
        }

        public void RemoveSelection()
        {
            BackColor = SystemColors.ControlLight;
        }

        private void SetMenuItemDetails()
        {
            lblItemName.Text = isWithinOrder ? MenuItem.ShortName : MenuItem.Name;
            lblPrice.Text = MenuItem.Price.ToString("c2");
            lblCount.Text = CurrentCount.ToString();
        }

        private void SetWidth()
        {
            lblItemName.MaximumSize = new Size(lblPrice.Location.X - lblItemName.Location.X - 50, 0);
            Width = Parent.Width - 10;
        }

        private void HandleComment()
        {
            if (Comment == null || Comment.Length == 0) flowContainer.Controls.Remove(lblComment);
            else lblComment.Text = CommentPrefix + Comment;
        }

        private void HandleOutOfStock()
        {
            if (MenuItem.StockQuantity == 0)
            {
                Controls.Remove(btnDecreaseCount);
                Controls.Remove(btnIncreaseCount);
                Controls.Remove(lblCount);

                lblPrice.Text = "Out of stock";
            }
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
            if (newCount > MenuItem.StockQuantity)
            {
                MessageBox.Show($"Only {MenuItem.StockQuantity} available in the stock!");
                return;
            }

            orderView.UpdateOrderedItem(MenuItem, newCount > CurrentCount);

            SetUpdatedCount(newCount);
        }

        private void btnDecreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(CurrentCount - 1);
        }

        private void btnIncreaseCount_Click(object sender, EventArgs e)
        {
            UpdateCount(CurrentCount + 1);
        }

        private void MenuItemControl_Click(object sender, EventArgs e)
        {
            BackColor = SystemColors.ActiveCaption;
            orderView.TriggerSelectItem(MenuItem);
        }
    }
}
