using Laba_4.Interfaces_Laba5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4.Classes_Laba4
{
    public class Vegetable : FoodProduct, IVitaminInfo
    {
        public string CultivationMethod { get; set; }

        public Vegetable() : base()
        {
            CultivationMethod = "Unknown";
        }

        public Vegetable(string name, double calories, DateTime expiration, string cultivationMethod)
            : base(name, calories, expiration)
        {
            CultivationMethod = cultivationMethod;
        }


        public override double GetCalories()
        {
            return CaloriesPer100g;
        }

        // Орієнтовні значення БЖВ для овочів
        public override string GetBzhvInfo()
        {
            return "Б: 1.2 г, Ж: 0.1 г, В: 5 г (орієнтовно для овочів)";
        }

        // Детальний опис овочу
        public override string GetNutritionInfo()
        {
            return $"{Name} (овоч, вирощування: {CultivationMethod}) — {CaloriesPer100g} ккал/100 г, придатний до {ExpirationDate.ToShortDateString()}";
        }

        // Інформація про вітамінний склад овочів
        public string GetVitaminContent()
        {
            return "Вітаміни: A, C, K (орієнтовно для овочів).";
        }

        // Формування рядка для відображення у списку продуктів
        public override string ToString()
        {
            return $"{Name} (овоч) — {CaloriesPer100g} ккал/100 г, вирощування: {CultivationMethod}, придатний до {ExpirationDate.ToShortDateString()}";
        }
    }
}
