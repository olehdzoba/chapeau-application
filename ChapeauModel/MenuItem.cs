using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class MenuItem
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public int StockQuantity { get; set; }
        public MenuItemType Type { get; set; }
        public decimal Price { get; set; }
        public double Vat { get; set; }
        public MenuCategoryType MenuCategoryType { get; set; }
    }
}
