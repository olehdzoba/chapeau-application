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

        private EmployeeService employeeService = new EmployeeService();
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

            Employee employee = employeeService.GetEmployeeByFullName(UsernameBox.Text);


            if (employee == null || employeeService.CheckPassword(employee, PinBox.Text) == false)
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
                layout.ShowView(layout.GetKitchenView());
            }
            if (employee.Position == EmployeePosition.Barman)
            {
                global.EmployeeAccount = employee;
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
