using Laba_4.Interfaces_Laba5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4.Classes_Laba4
{
    public class DairyProduct : FoodProduct, IAllergyInfo, IVitaminInfo
    {
        // Відсоток жиру в продукті
        public double FatPercentage { get; set; }

        // Ознака наявності лактози
        public bool IsLactoseFree { get; set; }

        public DairyProduct() : base()
        {
            FatPercentage = 0;
            IsLactoseFree = false;
        }

        public DairyProduct(string name, double calories, DateTime expiration, double fatPercentage, bool isLactoseFree)
            : base(name, calories, expiration)
        {
            FatPercentage = fatPercentage;
            IsLactoseFree = isLactoseFree;
        }

        // Розрахунок калорійності з урахуванням вмісту жиру
        public override double GetCalories()
        {
            return CaloriesPer100g + FatPercentage * 2;
        }

        // Орієнтовні БЖВ для молочних продуктів
        public override string GetBzhvInfo()
        {
            return $"Б: 3.2 г, Ж: {FatPercentage} г, В: 4.7 г (орієнтовно для молочних продуктів).";
        }

        // Детальний опис молочного продукту
        public override string GetNutritionInfo()
        {
            var lactoseInfo = IsLactoseFree ? "безлактозний" : "містить лактозу";
            return $"{Name} (молочний продукт, {lactoseInfo}) — {CaloriesPer100g} ккал/100 г, жирність: {FatPercentage}%, придатний до {ExpirationDate.ToShortDateString()}";
        }

        // Перевірка на наявність алергену, пов'язаного з молочними продуктами
        public bool CheckAllergy(string allergen)
        {
            var lowered = allergen.ToLower();

            if (lowered.Contains("лактоза") && !IsLactoseFree)
                return true;

            if (lowered.Contains("молочний білок"))
                return true;

            return false;
        }

        // Інформація про вітаміни в молочних продуктах
        public string GetVitaminContent()
        {
            return "Вітаміни: A, D, група B (орієнтовно для молочних продуктів).";
        }

        // Формування рядка для відображення у списку продуктів
        public override string ToString()
        {
            var lactoseInfo = IsLactoseFree ? "безлактозний" : "з лактозою";
            return $"{Name} (молочний продукт, {lactoseInfo}) — {CaloriesPer100g} ккал/100 г, жирність: {FatPercentage}%, придатний до {ExpirationDate.ToShortDateString()}";
        }
    }
}
