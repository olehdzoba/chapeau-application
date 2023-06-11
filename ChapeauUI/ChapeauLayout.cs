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
        private BillingView paymentView;

        private TableViewMenu tableViewMenu;
        public ChapeauLayout()
        {
            orderView = new OrderView(this);
            loginView = new LoginView(this);
            restaurantView = new RestaurauntView(this);
            kitchenView = new KitchenAndBarView(this);
            paymentView = new BillingView(this);
            tableViewMenu = new TableViewMenu(this);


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
        public BillingView GetPaymentView()
        {
            return paymentView;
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
                kitchenView,
                paymentView,
                tableViewMenu,
                kitchenView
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
            ShowView(kitchenView);
        }

        private void payingTheBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(paymentView);
        }
        
    }
}