using Laba_4.Interfaces_Laba5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4.Classes_Laba4
{
    public class Fruit : FoodProduct, IAllergyInfo, IVitaminInfo
    {
        public string CountryOfOrigin { get; set; }

        public Fruit() : base()
        {
            CountryOfOrigin = "Unknown";
        }

        public Fruit(string name, double calories, DateTime expiration, string countryOfOrigin)
            : base(name, calories, expiration)
        {
            CountryOfOrigin = countryOfOrigin;
        }

        public override double GetCalories()
        {
            return CaloriesPer100g * 1.05; //+фруктоза
        }

        // Орієнтовні значення БЖВ для фруктів
        public override string GetBzhvInfo()
        {
            return "Б: 0.5 г, Ж: 0.3 г, В: 14 г (орієнтовно для фруктів)";
        }

        // Детальний опис фрукта
        public override string GetNutritionInfo()
        {
            return $"{Name} (фрукт, країна: {CountryOfOrigin}) — {CaloriesPer100g} ккал/100 г, придатний до {ExpirationDate.ToShortDateString()}";
        }

        // Перевірка на наявність потенційно небезпечного алергену
        public bool CheckAllergy(string allergen)
        {
            var lowered = allergen.ToLower();
            var name = Name.ToLower();

            if (lowered.Contains("цитрус") && (name.Contains("апельсин") || name.Contains("лимон")))
                return true;

            if (lowered.Contains("тропічні") && (name.Contains("манго") || name.Contains("ананас")))
                return true;

            return false;
        }

        // Інформація про вітаміни, характерні для більшості фруктів
        public string GetVitaminContent()
        {
            return "Вітаміни: C, A, група B (орієнтовно для фруктів).";
        }

        // Формування рядка для відображення у списку продуктів
        public override string ToString()
        {
            return $"{Name} (фрукт) — {CaloriesPer100g} ккал/100 г, країна: {CountryOfOrigin}, придатний до {ExpirationDate.ToShortDateString()}";
        }
    }
}
