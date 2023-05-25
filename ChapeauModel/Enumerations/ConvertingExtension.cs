using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public static class ConvertingExtension
    {
        public static string ToDisplayString(this MenuCategory category)
        {
            switch (category)
            {
                case MenuCategory.SoftDrinks: return "Soft drinks";
                case MenuCategory.Beers: return "Beers on tap";
                case MenuCategory.SpiritDrinks: return "Spirit drinks";
                case MenuCategory.CoffeeTea: return "Coffee/Tea";
                default: return category.ToString();
            }
        }

        public static string ToDisplayString(this MenuItemType type)
        {
            switch (type)
            {
                case MenuItemType.NonAlcoholicDrink: return "Non-alcoholic drink";
                case MenuItemType.AlcoholicDrink: return "Alcoholic drink";
                default: return type.ToString();
            }
        }
    }
}
