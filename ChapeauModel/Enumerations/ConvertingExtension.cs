using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// TODO: converting does not work!

namespace ChapeauModel
{
    public static class ConvertingExtension
    {
        public static string ToString(this EmployeePosition position)
        {
            switch (position)
            {
                case EmployeePosition.Waiter: return "Waiter";
                case EmployeePosition.Barman: return "Barman";
                case EmployeePosition.Chef: return "Chef";
                case EmployeePosition.Manager: return "Manager";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this MenuCard card)
        {
            switch (card)
            {
                case MenuCard.Lunch: return "Lunch";
                case MenuCard.Dinner: return "Dinner";
                case MenuCard.Drinks: return "Drinks";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this MenuCategory category)
        {
            switch (category)
            {
                case MenuCategory.Starters: return "Starters";
                case MenuCategory.Mains: return "Mains";
                case MenuCategory.Desserts: return "Desserts";
                case MenuCategory.Beers: return "Beers";
                case MenuCategory.Wines: return "Wines";
                case MenuCategory.SpiritDrinks: return "Spirit drinks";
                case MenuCategory.CoffeeTea: return "Coffee/Tea";
                case MenuCategory.SoftDrinks: return "Soft drinks";
                case MenuCategory.Entrements: return "Entrements";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this MenuItemType type)
        {
            switch (type)
            {
                case MenuItemType.Food: return "Food";
                case MenuItemType.NonAlcoholicDrink: return "Non-alcoholic drink";
                case MenuItemType.AlcoholicDrink: return "Alcoholic drink";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this OrderItemStutus status)
        {
            switch (status)
            {
                case OrderItemStutus.Opened: return "Opened";
                case OrderItemStutus.Preparing: return "Preparing";
                case OrderItemStutus.Ready: return "Ready";
                case OrderItemStutus.Served: return "Served";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this PaymentType payment)
        {
            switch (payment)
            {
                case PaymentType.Cash: return "Cash";
                case PaymentType.Debit: return "Debit";
                case PaymentType.Credit: return "Credit";
                default: throw new NotImplementedException();
            }
        }

        public static string ToString(this TableStatus status)
        {
            switch (status)
            {
                case TableStatus.Free: return "Free";
                case TableStatus.Occupied: return "Occupied";
                case TableStatus.Reserved: return "Reserved";
                default: throw new NotImplementedException();
            }
        }
    }
}
