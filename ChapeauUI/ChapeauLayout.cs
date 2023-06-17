using ChapeauService;
using ChapeauModel;
using ChapeauModel.Enumerations;

namespace ChapeauUI
{
    public partial class ChapeauLayout : Form
    {
        private ApplicationState applicationState = ApplicationState.GetInstance();
        private OrderView orderView;
        private LoginView loginView;
        private RestaurauntView restaurantView;
        private KitchenBarView kitchenBarView;
        private PaymentView paymentView;
        private TableStatusView tableViewMenu;

        public UserControl ActiveView { get; private set; }

        public ChapeauLayout()
        {
            InitializeComponent();

            loginView = new LoginView(this);
            restaurantView = new RestaurauntView(this);
            tableViewMenu = new TableStatusView(this);
            orderView = new OrderView(this);
            kitchenBarView = new KitchenBarView(this);
            paymentView = new PaymentView(this);

            ActiveView = loginView;
        }

        public void ShowLoginView()
        {
            ShowView(loginView);
        }

        public void ShowRestaurantView()
        {
            ShowView(restaurantView);
        }

        public void ShowTableStatusView()
        {
            ShowView(tableViewMenu);
        }

        public void ShowOrderView()
        {
            ShowView(orderView);
        }

        public void ShowKitchenView()
        {
            kitchenBarView.SetViewMode(KitchenBarMode.Kitchen);
            ShowView(kitchenBarView);
        }

        public void ShowBarView()
        {
            kitchenBarView.SetViewMode(KitchenBarMode.Bar);
            ShowView(kitchenBarView);
        }

        public void ShowBillingView()
        {
            ShowView(paymentView);
        }

        public void Logout()
        {
            applicationState.CurrentTable = null;
            applicationState.EmployeeAccount = null;
            ShowView(loginView);
        }
        private void ChapeauLayout_Load(object sender, EventArgs e)
        {
            AddViewControls();
            ShowLoginView();
        }

        private void AddViewControls()
        {
            List<UserControl> views = new List<UserControl>()
            {
                orderView,
                loginView,
                restaurantView,
                tableViewMenu,
                kitchenBarView,
                paymentView,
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
            ActiveView.Hide();
            ActiveView = view;

            view.Show();
            view.BringToFront();

            ActiveView = view;

            // refreshing the form before fetching any data from the database to render UI smoothly
            Refresh();
        }
    }
}