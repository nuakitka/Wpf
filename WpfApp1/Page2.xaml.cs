using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class Page2 : Page
    {
        public Page2()
        {
            InitializeComponent();


            string resultText = $"ИТОГОВАЯ СТОИМОСТЬ:\n\n";


            resultText += $"Модель: {Auto.Model}\n";
            resultText += $"Цена модели: {Auto.Model_price} руб.\n\n";


            resultText += $"Двигатель: {Auto.Engine}\n";
            resultText += $"Цена двигателя: {Auto.Engine_price} руб.\n\n";


            resultText += $"Цвет: {Auto.Color}\n";
            resultText += $"Цена цвета: {Auto.Color_price} руб.\n\n";


            resultText += $"Доп. опции: {Auto.Options_price} руб.\n\n";


            int total = Auto.Model_price + Auto.Engine_price + Auto.Color_price + Auto.Options_price;





            resultText += $"ИТОГО: {total} руб.";


            Result.Text = resultText;
        }
    }
}