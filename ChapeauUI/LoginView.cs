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


            if (employee == null || employeeService.CheckPassword(employee, PinBox.Text) == false)
            {
                MessageBox.Show("Invalid credentials");
                return;
            }


            if (employee.Position == EmployeePosition.Waiter)
            {
                layout.ShowView(layout.GetRestaurauntView());
            }
            if (employee.Position == EmployeePosition.Chef)
            {
                layout.ShowView(layout.GetKitchenView());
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
    }
}
