using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChapeauModel;
using ChapeauService;

namespace ChapeauUI
{
    public partial class TableButtonControl : UserControl
    {
        private RestaurauntView restaurauntView;
        private Table buttonTable;

        public bool IsSelected { get; private set; } = false;

        public Table Table
        {
            get { return buttonTable; }
        }

        public TableButtonControl(RestaurauntView restaurauntView, Table buttonTable)
        {
            InitializeComponent();
            this.restaurauntView = restaurauntView;
            this.buttonTable = buttonTable;
        }

        public void RemoveSelection()
        {
            IsSelected = false;
            SetBackColor();
        }

        private void SetBackColor()
        {
            if (IsSelected)
                BackColor = Color.Blue;
            else if (buttonTable.Status == TableStatus.Free)
                BackColor = Color.Green;
            else
                BackColor = Color.Red;
        }

        public void DisplayOrderStatus(int preparedOrders, int runningOrders)
        {
            if (preparedOrders > 0) PreparingLbl.Text = $"Bring {preparedOrders} orders";
            else PreparingLbl.Hide();

            if (runningOrders > 0) RunnnigLbl.Text = $"{runningOrders} running.";
            else RunnnigLbl.Hide();
        }

        private void SetTableNumber()
        {
            Table_Number.Text = buttonTable.TableNumber.ToString();
        }

        private void TableButtonControl_Click(object sender, EventArgs e)
        {
            restaurauntView.DeselectAllTables();
            
            IsSelected = true;
            SetBackColor();

            if (IsSelected)
            {
                restaurauntView.SetSelectedTable(buttonTable);
                restaurauntView.UpdateMenuButtons();
            }
            else
            {
                restaurauntView.SetSelectedTable(null);
            }
        }

        private void TableButtonControl_Load(object sender, EventArgs e)
        {
            SetTableNumber();
            SetBackColor();
        }
    }
}
