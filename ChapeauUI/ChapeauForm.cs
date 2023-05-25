using ChapeauService;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class ChapeauForm : Form
    {
        private OrderView orderView = new OrderView();
        private PayingTheBill paymentView = new PayingTheBill();
        public ChapeauForm()
        {
            InitializeComponent();
            InitializeViews();
        }

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>();

            views.Add(orderView);

            // ARTEM: I did fix it so you can see it when you click on the strip menu button
            // although, you need to make it a normal user control as any other one
            // the next line should be removed accordingly
            paymentView.InitializeComponent(); // i made the Initializecomponent public class, idk hwo to make it otherwise
            views.Add(paymentView);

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

        private void payingTheBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowView(paymentView);
        }
    }
}