using ChapeauService;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class ChapeauLayout : Form
    {
        private OrderView orderView;
        private LoginView loginView;
        private RestaurauntView restaurantView;
        private KitchenAndBarView kitchenView;
        private KitchenAndBarView barView;

        public ChapeauLayout()
        {
            orderView = new OrderView(this);
            loginView = new LoginView(this);
            restaurantView = new RestaurauntView(this);
            kitchenView = new KitchenAndBarView(this);
            barView = new KitchenAndBarView(this);

            InitializeComponent();
            InitializeViews();
        }

        public OrderView GetOrderView()
        {
            return orderView;
        }

        public LoginView GetLoginView()
        {
            return loginView;
        }

        public KitchenAndBarView GetKitchenView()
        {
            return kitchenView;
        }

        public RestaurauntView GetRestaurauntView()
        {
            return restaurantView;
        }

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>()
            {
                orderView,
                loginView,
                restaurantView,
                kitchenView,
                barView
            };

            foreach (UserControl view in views)
            {
                view.Dock = DockStyle.Fill;
                view.Hide();
                Controls.Add(view);
            }
        }

        public void ShowView(UserControl view)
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
            orderView.LoadMenu(MenuCardType.Lunch, MenuCategoryType.Starters);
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
            kitchenView.currentViewMode = ChapeauModel.Enumerations.ViewMode.Kitchen; // should be inside kitcvhenbarview, but since we have toolstrip for now, it must stay
            kitchenView.lblKitchenView.Text = "Kitchen View"; // should be inside kitcvhenbarview, but since we have toolstrip for now, it must stay
            ShowView(kitchenView);
        }

        private void barViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            barView.currentViewMode = ChapeauModel.Enumerations.ViewMode.Bar; // should be inside kitcvhenbarview, but since we have toolstrip for now, it must stay
            barView.lblKitchenView.Text = "Bar View"; // should be inside kitcvhenbarview, but since we have toolstrip for now, it must stay
            ShowView(barView);
        }
    }
}