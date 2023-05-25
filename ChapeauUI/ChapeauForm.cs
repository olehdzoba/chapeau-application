using ChapeauService;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class ChapeauForm : Form
    {
        private OrderView orderView = new OrderView();
        private Login login = new Login();
        private SeatingGuests seatingGuests = new SeatingGuests();
        private KitchenLayoutPanel kitchenLayoutPanel = new KitchenLayoutPanel();
        public ChapeauForm()
        {
            InitializeComponent();
            InitializeViews();
        }

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>();

            views.Add(orderView);
            views.Add(login);
            views.Add(seatingGuests);
            views.Add(kitchenLayoutPanel);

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
            ShowView(login);
        }

        private void seatingGuestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(seatingGuests);
        }

        private void kitchenViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(kitchenLayoutPanel);
        }
    }
}