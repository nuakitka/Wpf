using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class Page1 : Page
    {
        private int options_result = 0;

        public Page1()
        {
            InitializeComponent();

            // Показываем текущую цену
            UpdatePriceDisplay();
        }

        private void ColorBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorBox.SelectedItem is ComboBoxItem selectedItem && ColorBox.SelectedIndex > 0)
            {
                string selectedText = selectedItem.Content.ToString();
                Auto.Color = selectedText;

                // Устанавливаем цену цвета
                if (selectedText == "Черный")
                {
                    Auto.Color_price = 20000;
                }
                else if (selectedText == "Белый")
                {
                    Auto.Color_price = 30000;
                }

                // Обновляем итоговую цену и отображение
                Auto.calculate();
                UpdatePriceDisplay();
                MessageBox.Show($"Цвет: {Auto.Color}, Цена: {Auto.Color_price}");
            }
        }

        private void UpdatePriceDisplay()
        {
            Result.Text = $"Текущая цена: {Auto.total_price} руб.";
        }

        // Обработчики для чекбоксов
        private void Wheel_Checked(object sender, RoutedEventArgs e)
        {
            options_result += 20000;
            UpdateOptionsPrice();
        }

        private void Wheel_Unchecked(object sender, RoutedEventArgs e)
        {
            options_result -= 20000;
            UpdateOptionsPrice();
        }

        private void Wheels_Checked(object sender, RoutedEventArgs e)
        {
            options_result += 20000;
            UpdateOptionsPrice();
        }

        private void Wheels_Unchecked(object sender, RoutedEventArgs e)
        {
            options_result -= 20000;
            UpdateOptionsPrice();
        }

        private void Radio_Checked(object sender, RoutedEventArgs e)
        {
            options_result += 20000;
            UpdateOptionsPrice();
        }

        private void Radio_Unchecked(object sender, RoutedEventArgs e)
        {
            options_result -= 20000;
            UpdateOptionsPrice();
        }

        private void Gaz_Checked(object sender, RoutedEventArgs e)
        {
            options_result += 20000;
            UpdateOptionsPrice();
        }

        private void Gaz_Unchecked(object sender, RoutedEventArgs e)
        {
            options_result -= 20000;
            UpdateOptionsPrice();
        }

        private void UpdateOptionsPrice()
        {
            Auto.Options_price = options_result;
            Auto.calculate();
            UpdatePriceDisplay();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page2());
        }
    }
}