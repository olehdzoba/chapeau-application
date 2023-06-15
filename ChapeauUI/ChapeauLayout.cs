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
        private BillingView billingView;
        private TableViewMenu tableViewMenu;

        public UserControl ActiveView { get; private set; }

        public ChapeauLayout()
        {
            InitializeComponent();

            loginView = new LoginView(this);
            restaurantView = new RestaurauntView(this);
            tableViewMenu = new TableViewMenu(this);
            orderView = new OrderView(this);
            kitchenBarView = new KitchenBarView(this);
            billingView = new BillingView(this);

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
            ShowView(billingView);
        }

        public void Logout()
        {
            ShowView(loginView);
            applicationState.CurrentTable = null;
            applicationState.EmployeeAccount = null;
        }
        private void ChapeauLayout_Load(object sender, EventArgs e)
        {
            AddViewControls();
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
                billingView,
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
            applicationState.CurrentTable = new Table
            {
                TableId = 1,
                TableNumber = 1,
                Status = TableStatus.Occupied
            };

            applicationState.EmployeeAccount = new Employee
            {
                EmployeeNumber = 233,
                FirstName = "Test Maria",
                LastName = "No Name",
                Position = EmployeePosition.Waiter
            };
            
            ActiveView.Hide();
            ActiveView = view;

            view.Show();
            view.BringToFront();

            ActiveView = view;

            // to render UI smoothly, refresh the form before fetching any data from the database 
            Refresh();
        }

        private void takingOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowOrderView();
        }

        private void logInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLoginView();
        }

        private void seatingGuestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowRestaurantView();
        }

        private void kitchenViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowKitchenView();
        }

        private void barViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowBarView();
        }
        private void payingTheBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowBillingView();
        }
        
    }
}