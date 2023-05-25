using ChapeauService;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class ChapeauForm : Form
    {
        private OrderView orderView = new OrderView();
        private LoginView loginView = new LoginView();
        private RestaurauntView restaurantView = new RestaurauntView();
        private KitchenView kitchenView = new KitchenView();

        public ChapeauForm()
        {
            InitializeComponent();
            InitializeViews();
        }

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>()
            {
                orderView,
                loginView,
                restaurantView,
                kitchenView
            };

            foreach (UserControl view in views)
            {
                view.Dock = DockStyle.Fill;
                view.Hide();
                Controls.Add(view);
            }
        }

        private void ShowView(UserControl view)
        {
            view.Show();
            view.BringToFront();

            // to render ui smoothly we need to refresh the form
            // before fetching any data from the database 
            Refresh();
        }

        private void takingOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(orderView);
            orderView.LoadMenu(MenuCard.Lunch);
        }

        private void logInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(loginView);
        }

        private void seatingGuestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(restaurantView);
        }

        private void kitchenViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(kitchenView);
        }
    }
}