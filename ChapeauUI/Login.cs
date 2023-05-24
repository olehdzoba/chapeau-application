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
    public partial class Login : UserControl
    {
        private string userUsername;
        private string userPassword;

        private List<Employee> employees = new List<Employee>();
        private EmployeeService employeeService = new EmployeeService();
        private EmployeeDao employeeDao = new EmployeeDao();
        public Login()
        {
            InitializeComponent();
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            foreach(Employee emp in employees)
            {
                if(emp.FirstName.Equals(userUsername))
                {
                    if (emp.Password.Equals(userPassword))
                    {
                        this.Hide();
                        SeatingGuests sg = new SeatingGuests();
                        sg.Show();
                    }
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            ContactLbl.Hide();
            employees = employeeService.GetAllEmployees(employeeDao);
        }

        private void ForgotLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Show();
        }

        private void ContactLbl_Click(object sender, EventArgs e)
        {
            ContactLbl.Hide();
        }

        private void UsernameBox_TextChanged(object sender, EventArgs e)
        {
            userUsername = UsernameBox.Text;
        }

        private void PinBox_TextChanged(object sender, EventArgs e)
        {
            userPassword = PinBox.Text;
        }
    }
}
