using Laba_4.Classes_Laba4;
using Laba_4.Interfaces_Laba5;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        // Колекція продуктів для роботи в інтерфейсі
        private readonly ObservableCollection<INutritionalInfo> _products;

        public MainWindow()
        {
            InitializeComponent();

            // Ініціалізація колекції продуктів
            _products = new ObservableCollection<INutritionalInfo>();

            // Прив'язка колекції до списку продуктів
            ProductsListBox.ItemsSource = _products;

            // Прив'язка колекції до комбобоксу на другому табі
            DetailsProductComboBox.ItemsSource = _products;

            // Встановлення значень за замовчуванням
            ProductTypeComboBox.SelectedIndex = 0;
            ExpirationDatePicker.SelectedDate = DateTime.Now;
        }

        private void ProductTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // У цьому методі відбувається налаштування підписів та полів
            // залежно від обраного типу продукту.
            if (ProductTypeComboBox.SelectedItem is ComboBoxItem item)
            {
                var type = item.Content.ToString();

                if (type == "Fruit")
                {
                    ExtraFieldLabel.Text = "Країна:";
                    LactoseFreeCheckBox.Visibility = Visibility.Collapsed;
                }
                else if (type == "Vegetable")
                {
                    ExtraFieldLabel.Text = "Метод вирощування:";
                    LactoseFreeCheckBox.Visibility = Visibility.Collapsed;
                }
                else if (type == "DairyProduct")
                {
                    ExtraFieldLabel.Text = "Жирність (%):";
                    LactoseFreeCheckBox.Visibility = Visibility.Visible;
                }
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            // У цьому методі відбувається додавання нового продукту до колекції
            // на основі введених користувачем даних.

            try
            {
                if (ProductTypeComboBox.SelectedItem is not ComboBoxItem item)
                {
                    MessageBox.Show("Необхідно обрати тип продукту.");
                    return;
                }

                var type = item.Content.ToString();

                if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                {
                    MessageBox.Show("Необхідно вказати назву продукту.");
                    return;
                }

                if (!double.TryParse(CaloriesTextBox.Text, out double calories))
                {
                    MessageBox.Show("Калорійність має бути числом.");
                    return;
                }

                var expiration = ExpirationDatePicker.SelectedDate ?? DateTime.Now;
                var extra = ExtraFieldTextBox.Text;

                INutritionalInfo product;

                if (type == "Fruit")
                {
                    // Створення екземпляра фрукта з використанням країни походження
                    product = new Fruit(NameTextBox.Text, calories, expiration, extra);
                }
                else if (type == "Vegetable")
                {
                    // Створення екземпляра овочу з використанням методу вирощування
                    product = new Vegetable(NameTextBox.Text, calories, expiration, extra);
                }
                else
                {
                    // Створення екземпляра молочного продукту з використанням жирності та ознаки лактози
                    if (!double.TryParse(extra, out double fat))
                    {
                        MessageBox.Show("Жирність має бути числовим значенням.");
                        return;
                    }

                    bool lactoseFree = LactoseFreeCheckBox.IsChecked == true;

                    product = new DairyProduct(NameTextBox.Text, calories, expiration, fat, lactoseFree);
                }

                // Додавання продукту до колекції
                _products.Add(product);

                // Оновлення списку продуктів
                ProductsListBox.Items.Refresh();
                DetailsProductComboBox.Items.Refresh();

                // Очищення полів введення
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка при додаванні продукту: {ex.Message}");
            }
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            // У цьому методі відбувається виклик методів калькулятора
            // для обчислення середньої калорійності по кожній групі продуктів.

            try
            {
                var calculator = new FoodCalculator();
                var list = _products.ToList();

                double avgFruits = calculator.CalculateAverageCaloriesForFruits(list);
                double avgVegetables = calculator.CalculateAverageCaloriesForVegetables(list);
                double avgDairy = calculator.CalculateAverageCaloriesForDairyProducts(list);

                AvgFruitsTextBlock.Text = avgFruits.ToString("F2");
                AvgVegetablesTextBlock.Text = avgVegetables.ToString("F2");
                AvgDairyTextBlock.Text = avgDairy.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка при обчисленнях: {ex.Message}");
            }
        }

        private void DetailsProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // У цьому методі відбувається відображення детальної інформації
            // про обраний продукт на другому табі.

            if (DetailsProductComboBox.SelectedItem is INutritionalInfo product)
            {
                DetailsCaloriesText.Text = product.GetCalories().ToString("F2");
                DetailsBzhvText.Text = product.GetBzhvInfo();

                if (product is IVitaminInfo vitaminInfo)
                {
                    DetailsVitaminsText.Text = vitaminInfo.GetVitaminContent();
                }
                else
                {
                    DetailsVitaminsText.Text = "Інформація про вітаміни відсутня.";
                }

                AllergyResultText.Text = string.Empty;
            }
            else
            {
                DetailsCaloriesText.Text = string.Empty;
                DetailsBzhvText.Text = string.Empty;
                DetailsVitaminsText.Text = string.Empty;
                AllergyResultText.Text = string.Empty;
            }
        }

        private void CheckAllergyButton_Click(object sender, RoutedEventArgs e)
        {
            // У цьому методі виконується перевірка продукту на наявність заданого алергену.

            if (DetailsProductComboBox.SelectedItem is IAllergyInfo allergyInfo)
            {
                string allergen = AllergenInputTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(allergen))
                {
                    AllergyResultText.Text = "Необхідно ввести назву алергену.";
                    return;
                }

                bool result = allergyInfo.CheckAllergy(allergen);

                AllergyResultText.Text = result
                    ? "Продукт може бути небезпечним при вказаній алергії."
                    : "Ознак наявності вказаного алергену в продукті не виявлено.";
            }
            else
            {
                AllergyResultText.Text = "Для обраного продукту інформація про алергени недоступна.";
            }
        }

        private void ClearFields()
        {
            // У цьому методі виконується очищення полів введення після додавання продукту.
            NameTextBox.Clear();
            CaloriesTextBox.Clear();
            ExtraFieldTextBox.Clear();
            LactoseFreeCheckBox.IsChecked = false;
            ExpirationDatePicker.SelectedDate = DateTime.Now;
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            // Очищення колекції продуктів
            _products.Clear();

            // Оновлення відображення списків
            ProductsListBox.Items.Refresh();
            DetailsProductComboBox.Items.Refresh();

            // Очищення результатів обчислень
            AvgFruitsTextBlock.Text = "";
            AvgVegetablesTextBlock.Text = "";
            AvgDairyTextBlock.Text = "";

            // Очищення панелі з детальною інформацією
            DetailsCaloriesText.Text = "";
            DetailsBzhvText.Text = "";
            DetailsVitaminsText.Text = "";
            AllergyResultText.Text = "";
            AllergenInputTextBox.Text = "";
        }
    }
}