using Laba_4.Interfaces_Laba5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_4.Classes_Laba4
{
    public class FoodCalculator
    {
        // Обчислення середньої калорійності для фруктів
        public double CalculateAverageCaloriesForFruits(List<INutritionalInfo> items)
        {
            double sum = 0;
            int count = 0;

            // Перебір усіх елементів колекції
            foreach (var item in items)
            {
                // Перевірка, чи є елемент фруктом
                if (item is Fruit fruit)
                {
                    sum += fruit.GetCalories();
                    count++;
                }
            }

            // Перевірка на наявність фруктів для уникнення ділення на нуль
            if (count == 0)
                return 0;

            return sum / count;
        }

        // Обчислення середньої калорійності для овочів
        public double CalculateAverageCaloriesForVegetables(List<INutritionalInfo> items)
        {
            double sum = 0;
            int count = 0;

            // Перебір усіх елементів
            foreach (var item in items)
            {
                if (item is Vegetable vegetable)
                {
                    sum += vegetable.GetCalories();
                    count++;
                }
            }

            if (count == 0)
                return 0;

            return sum / count;
        }

        // Обчислення середньої калорійності для молочних продуктів
        public double CalculateAverageCaloriesForDairyProducts(List<INutritionalInfo> items)
        {
            double sum = 0;
            int count = 0;

            // Перебір усіх елементів
            foreach (var item in items)
            {
                if (item is DairyProduct dairy)
                {
                    sum += dairy.GetCalories();
                    count++;
                }
            }

            if (count == 0)
                return 0;

            return sum / count;
        }
    }
}
