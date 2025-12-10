using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    static public class Auto
    {
        static public string Model;
        static public int Model_price;
        static public string Engine;
        static public int Engine_price;
        static public int total_price;
        static public string Color;
        static public int Color_price;
        static public string Options;
        static public int Options_price;
        static public string contact_data;
        static public void calculate()
        {
            total_price = Model_price + Engine_price + Color_price;
        }
    }
}
