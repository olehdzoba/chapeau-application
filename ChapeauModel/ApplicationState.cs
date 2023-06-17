using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class ApplicationState
    {
        private static ApplicationState instance;
        
        public Employee? EmployeeAccount { get; set; }
        
        public Table? CurrentTable {  get; set; }

        private ApplicationState() {}

        public static ApplicationState GetInstance()
        {
            if (instance == null)
                instance = new ApplicationState();
            return instance;
        }
    }
}
