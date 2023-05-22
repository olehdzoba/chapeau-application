using ChapeauModel;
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
    public partial class MenuCategorySeperation : UserControl
    {
        public MenuCategorySeperation(MenuCategory category)
        {
            InitializeComponent();
            lblCategory.Text = category.ToDisplayString();
        }
    }
}
