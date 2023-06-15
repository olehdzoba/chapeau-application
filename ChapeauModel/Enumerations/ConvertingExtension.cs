using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public static class ConvertingExtension
    {
        public static string ToDisplayString(this MenuCategoryType category)
        {
            switch (category)
            {
                case MenuCategoryType.SoftDrinks: return "Soft";
                case MenuCategoryType.SpiritDrinks: return "Spirit";
                case MenuCategoryType.CoffeeTea: return "Coffee";
                default: return category.ToString();
            }
        }
    }
}
