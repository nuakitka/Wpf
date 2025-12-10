using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Model_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Model.SelectedItem is ComboBoxItem selectedItem && Model.SelectedIndex > 0)
            {
                string selectedText = selectedItem.Content.ToString();
                Auto.Model = selectedText;
                if (selectedText == "Гранта")
                {
                    Auto.Model_price = 2000000;
                }
                else if (selectedText == "Веста")
                {
                    Auto.Model_price = 3000000;
                }
                Auto.calculate();

            }
        }

        private void Engine_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Engine.SelectedItem is ComboBoxItem selectedItem && Engine.SelectedIndex > 0)
            {
                string selectedText = selectedItem.Content.ToString();
                Auto.Engine = selectedText;

                if (selectedText == "Шестнарь")
                {
                    Auto.Engine_price = 200000;
                }
                else if (selectedText == "Паровой двигатель")
                {
                    Auto.Engine_price = 300000;
                }

                Auto.calculate();
            
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Model.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите модель автомобиля!");
                return;
            }

            if (Engine.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите двигатель!");
                return;
            }
            StartPanel.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;


            MainFrame.NavigationService.Navigate(new Page1());
        }
    }
}