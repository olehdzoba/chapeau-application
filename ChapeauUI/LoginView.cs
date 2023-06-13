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
using ChapeauService;

namespace ChapeauUI
{
    public partial class LoginView : UserControl
    {
        private ChapeauLayout layout;


        private ApplicationState global;
        public LoginView(ChapeauLayout layout)
        {
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;
            this.layout = layout;
            InitializeComponent();
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {

            Employee employee = EmployeeService.GetEmployeeByFullName(UsernameBox.Text);


            if (employee == null || EmployeeService.CheckPassword(employee, PinBox.Text) == false)
            {
                MessageBox.Show("Invalid credentials");
                return;
            }

            if (employee.Position == EmployeePosition.Waiter)
            {
                global.EmployeeAccount = employee;
                layout.ShowView(layout.GetRestaurauntView());
            }
            if (employee.Position == EmployeePosition.Chef)
            {
                global.EmployeeAccount = employee;
                layout.ShowView(layout.GetKitchenAndBarView());
            }
            if (employee.Position == EmployeePosition.Barman)
            {
                global.EmployeeAccount = employee;
                layout.ShowView(layout.GetKitchenAndBarView());
            }
        }

        private void ForgotLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Show();
        }

        private void ContactLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Hide();
        }

        private void UsernameLbl_Click(object sender, EventArgs e)
        {

        }
    }
}
