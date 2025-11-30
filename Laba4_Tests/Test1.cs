using Laba_4.Classes_Laba4;
using Laba_4.Interfaces_Laba5;

namespace Laba4_Tests
{
    [TestClass]
    public class FoodCalculatorTests
    {
        [TestMethod]
        public void CalculateAverageCaloriesForFruits_UsesOnlyFruits()
        {
            // Перевірка того, що при обчисленні середньої калорійності фруктів
            // у розрахунок беруться лише об'єкти типу Fruit.

            var products = new List<INutritionalInfo>
            {
                new Fruit("Яблуко", 100, DateTime.Now.AddDays(5), "Україна"),
                new Fruit("Груша", 80, DateTime.Now.AddDays(4), "Україна"),
                new Vegetable("Помідор", 20, DateTime.Now.AddDays(7), "Тепличний"),
                new DairyProduct("Молоко", 60, DateTime.Now.AddDays(3), 2.5, false)
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForFruits(products);

            // Очікуваний результат: середнє значення калорійності двох фруктів.
            // Для фруктів використовується формула: CaloriesPer100g * 1.05.
            double appleCalories = 100 * 1.05;
            double pearCalories = 80 * 1.05;
            double expected = (appleCalories + pearCalories) / 2.0;

            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        public void CalculateAverageCaloriesForFruits_NoFruits_ReturnsZero()
        {
            // Перевірка того, що при відсутності фруктів метод повертає нуль.

            var products = new List<INutritionalInfo>
            {
                new Vegetable("Помідор", 20, DateTime.Now.AddDays(7), "Тепличний"),
                new DairyProduct("Сир", 250, DateTime.Now.AddDays(10), 30, false)
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForFruits(products);

            Assert.AreEqual(0, result, 0.0001);
        }

        [TestMethod]
        public void CalculateAverageCaloriesForVegetables_UsesOnlyVegetables()
        {
            // Перевірка того, що при обчисленні середньої калорійності овочів
            // враховуються лише об'єкти типу Vegetable.

            var products = new List<INutritionalInfo>
            {
                new Fruit("Яблуко", 100, DateTime.Now.AddDays(5), "Україна"),
                new Vegetable("Помідор", 20, DateTime.Now.AddDays(7), "Тепличний"),
                new Vegetable("Морква", 30, DateTime.Now.AddDays(10), "Органічний"),
                new DairyProduct("Кефір", 50, DateTime.Now.AddDays(4), 2.5, true)
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForVegetables(products);

            // Для овочів метод GetCalories повертає базову калорійність.
            double tomatoCalories = 20;
            double carrotCalories = 30;
            double expected = (tomatoCalories + carrotCalories) / 2.0;

            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        public void CalculateAverageCaloriesForVegetables_NoVegetables_ReturnsZero()
        {
            // Перевірка того, що при відсутності овочів метод повертає нуль.

            var products = new List<INutritionalInfo>
            {
                new Fruit("Груша", 80, DateTime.Now.AddDays(4), "Україна"),
                new DairyProduct("Йогурт", 90, DateTime.Now.AddDays(6), 3.2, false)
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForVegetables(products);

            Assert.AreEqual(0, result, 0.0001);
        }

        [TestMethod]
        public void CalculateAverageCaloriesForDairyProducts_UsesOnlyDairy()
        {
            // Перевірка того, що при обчисленні середньої калорійності молочних продуктів
            // у розрахунок потрапляють тільки об'єкти DairyProduct.

            var products = new List<INutritionalInfo>
            {
                new Fruit("Яблуко", 100, DateTime.Now.AddDays(5), "Україна"),
                new Vegetable("Помідор", 20, DateTime.Now.AddDays(7), "Тепличний"),
                new DairyProduct("Молоко", 60, DateTime.Now.AddDays(3), 2.5, false),
                new DairyProduct("Сир", 250, DateTime.Now.AddDays(10), 30, false)
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForDairyProducts(products);

            // Для молочних продуктів використовується формула:
            // GetCalories = CaloriesPer100g + FatPercentage * 2.
            double milkCalories = 60 + 2.5 * 2;   // 60 + 5 = 65
            double cheeseCalories = 250 + 30 * 2; // 250 + 60 = 310
            double expected = (milkCalories + cheeseCalories) / 2.0;

            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        public void CalculateAverageCaloriesForDairyProducts_NoDairy_ReturnsZero()
        {
            // Перевірка того, що при відсутності молочних продуктів метод повертає нуль.

            var products = new List<INutritionalInfo>
            {
                new Fruit("Груша", 80, DateTime.Now.AddDays(4), "Україна"),
                new Vegetable("Огірок", 15, DateTime.Now.AddDays(6), "Поливний")
            };

            var calculator = new FoodCalculator();

            double result = calculator.CalculateAverageCaloriesForDairyProducts(products);

            Assert.AreEqual(0, result, 0.0001);
        }
    }

    [TestClass]
    public class DairyProductTests
    {
        [TestMethod]
        public void GetCalories_DairyProductUsesFatPercentage()
        {
            // Перевірка того, що калорійність молочного продукту
            // розраховується з урахуванням відсотка жиру.

            var dairy = new DairyProduct("Сир", 250, DateTime.Now.AddDays(10), 30, false);

            double result = dairy.GetCalories();

            // Очікуване значення: 250 + 30 * 2 = 310.
            double expected = 250 + 30 * 2;

            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        public void CheckAllergy_ReturnsTrueForLactoseAllergenWhenNotLactoseFree()
        {
            // Перевірка того, що при алергії на лактозу продукт з лактозою
            // визначається як потенційно небезпечний.

            var dairy = new DairyProduct("Молоко", 60, DateTime.Now.AddDays(5), 2.5, false);

            bool hasAllergy = dairy.CheckAllergy("лактоза");

            Assert.IsTrue(hasAllergy);
        }

        [TestMethod]
        public void CheckAllergy_ReturnsFalseForLactoseAllergenWhenLactoseFree()
        {
            // Перевірка того, що безлактозний продукт не позначається як алерген
            // при алергії на лактозу.

            var dairy = new DairyProduct("Молоко без лактози", 60, DateTime.Now.AddDays(5), 2.5, true);

            bool hasAllergy = dairy.CheckAllergy("лактоза");

            Assert.IsFalse(hasAllergy);
        }
    }
}
