using ChapeauDAL;
using ChapeauModel;
using ChapeauService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChapeauUI
{
    public partial class LoginView : UserControl
    {
        private ChapeauLayout layout;
        
        private EmployeeService employeeService = new EmployeeService();
        
        public LoginView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            
            Employee employee = employeeService.GetEmployeeByUsername(UsernameBox.Text);

            if(employee == null || employee.PasswordHash != PinBox.Text)
            {
                MessageBox.Show("Invalid credentials");
                return;
            }

            if(employee.Position == "Waiter")
            {
                layout.ShowView(layout.GetRestaurauntView());
            }
            if (employee.Position == "Chef")
            {
                layout.ShowView(layout.GetKitchenView());
            }

            // TODO: redirect from one payment screen to another
            /**
             * billingView = layout.GetBillingView()
             * billingView.SetTotalPrice(...)
             * layout.ShowView(billingView);
             */

        }



        private void Login_Load(object sender, EventArgs e)
        {
            ContactLbl.Hide();
        }

        private void ForgotLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Show();
        }

        private void ContactLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Hide();
        }
    }
}
