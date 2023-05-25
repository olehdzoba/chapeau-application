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
        private List<Employee> employees = new List<Employee>();
        private EmployeeService employeeService = new EmployeeService();
        
        public LoginView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            employees = employeeService.GetAllEmployees();

            foreach (Employee emp in employees)
            {
                //if(emp.FirstName == userUsername)          
                //{
                //    if (emp.Password == userPassword)
                //    {
                //        this.Hide();
                //        RestaurauntView sg = new RestaurauntView();
                //        sg.Show();
                //    }
                //}
            }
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
