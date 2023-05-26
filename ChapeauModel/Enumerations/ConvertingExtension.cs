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
                case MenuCategoryType.SoftDrinks: return "Soft drinks";
                case MenuCategoryType.Beers: return "Beers on tap";
                case MenuCategoryType.SpiritDrinks: return "Spirit drinks";
                case MenuCategoryType.CoffeeTea: return "Coffee/Tea";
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
