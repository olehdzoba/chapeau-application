using ChapeauService;
using ChapeauModel;
using ChapeauModel.Enumerations;

namespace ChapeauUI
{
    public partial class ChapeauLayout : Form
    {
        private OrderView orderView;
        private LoginView loginView;
        private RestaurauntView restaurantView;
        private KitchenAndBarView kitchenAndBarView;
        private BillingView billingView;
        private TableViewMenu tableViewMenu;

        public UserControl ActiveView { get; set; }


        public ChapeauLayout()
        {
            orderView = new OrderView(this);
            loginView = new LoginView(this);
            restaurantView = new RestaurauntView(this);
            kitchenAndBarView = new KitchenAndBarView(this);
            tableViewMenu = new TableViewMenu(this);
            billingView = new BillingView(this);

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

        public KitchenAndBarView GetKitchenAndBarView()
        {
            return kitchenAndBarView;
        }

        public RestaurauntView GetRestaurauntView()
        {
            return restaurantView;
        }
        public BillingView GetBillingView()
        {
            return billingView;
        }

        public TableViewMenu GetTableStaus()
        {
            return tableViewMenu;
        }

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>()
            {
                orderView,
                loginView,
                restaurantView,
                tableViewMenu,
                kitchenAndBarView,
                billingView,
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
            ActiveView?.Hide(); // Hide the currently active view, if any

            view.Dock = DockStyle.Fill;
            view.Show();
            view.BringToFront();

            ActiveView = view;

            // to render UI smoothly, refresh the form before fetching any data from the database 
            Refresh();
        }

        private void takingOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationState global = ApplicationState.GetInstance();
            // TODO: mocking; remove later;
            global.CurrentTable = new Table()
            {
                TableId = 1,
                TableNumber = 1,
                Status = TableStatus.Occupied,
            };

            global.EmployeeAccount = new Employee()
            {
                ID = 233 // should be employee number
            };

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
            kitchenAndBarView.SetViewMode(ViewMode.Kitchen);
            ShowView(kitchenAndBarView);
        }

        private void barViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            kitchenAndBarView.SetViewMode(ViewMode.Bar);
            ShowView(kitchenAndBarView);
        }
        private void payingTheBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(billingView);
        }
        
    }
}