using Laba_4.Interfaces_Laba5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4.Classes_Laba4
{
    public abstract class FoodProduct : INutritionalInfo
    {
        public string Name { get; set; }
        public double CaloriesPer100g { get; set; }
        public DateTime ExpirationDate { get; set; }

        protected FoodProduct()
        {
            Name = "Unknown";
            CaloriesPer100g = 0;
            ExpirationDate = DateTime.Now;
        }
        protected FoodProduct(string name, double calories, DateTime expiration)
        {
            Name = name;
            CaloriesPer100g = calories;
            ExpirationDate = expiration;
        }

        // Базовий розрахунок калорійності продукту
        public virtual double GetCalories()
        {
            return CaloriesPer100g;
        }

        // Базова інформація про БЖВ
        public virtual string GetBzhvInfo()
        {
            return "БЖВ не вказано.";
        }

        // Базовий опис харчової цінності
        public virtual string GetNutritionInfo()
        {
            return $"{Name}: {CaloriesPer100g} ккал на 100 г, придатний до {ExpirationDate.ToShortDateString()}";
        }

        // Текстове представлення об'єкта для відображення у списку
        public override string ToString()
        {
            return GetNutritionInfo();
        }
    }
}
