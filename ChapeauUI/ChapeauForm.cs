using ChapeauService;
using ChapeauModel;

namespace ChapeauUI
{
    public partial class ChapeauForm : Form
    {
        public ChapeauForm()
        {
            InitializeComponent();
            InitializeControls();
        }

        public void InitializeControls()
        {
            List<MenuItem> items = MenuItemsService.GetAll();
            MenuItemsList list = new MenuItemsList(items);
            Controls.Add(list);
        }
    }
}