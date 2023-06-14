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
        private ApplicationState applicationState = ApplicationState.GetInstance();
        private ChapeauLayout chapeauLayout;
        public LoginView(ChapeauLayout layout)
        {
            InitializeComponent();
            this.chapeauLayout = layout;
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            Employee employee = EmployeeService.GetEmployeeByFullname(UsernameBox.Text);

            if (employee == null)
            {
                MessageBox.Show("User was not found!");
                return;
            }

            bool isPasswordCorrect = EmployeeService.CheckPassword(employee, PinBox.Text);

            if (!isPasswordCorrect)
            {
                MessageBox.Show("Password was not correct!");
                return;
            }

            applicationState.EmployeeAccount = employee;

            switch (employee.Position)
            {
                case EmployeePosition.Waiter:
                    chapeauLayout.ShowRestaurantView();
                    break;
                case EmployeePosition.Chef:
                    chapeauLayout.ShowKitchenView();
                    break;
                case EmployeePosition.Barman:
                    chapeauLayout.ShowBarView();
                    break;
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

        private void LoginView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            UsernameBox.Clear();
            PinBox.Clear();
        }
    }
}
