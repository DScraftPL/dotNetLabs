using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabyZDotNeta2
{
    public class Fruit
    {
        public required string Name { get; set; }
        public bool IsSweet { get; set; }
        public decimal Price { get; set; }
        public decimal UsdPrice => Price / UsdCourse.Current;

        public static Fruit Create()
        {
            Random r = new();
            string[] names = ["Apple", "Banana", "Cherry", "Durian", "Edelberry", "Grape", "Jackfruit"];
            return new Fruit
            {
                Name = names[r.Next(names.Length)],
                IsSweet = r.NextDouble() > 0.5,
                Price = (decimal) r.NextDouble() * 10
            };
        }

        public static string FormatUsdPrice(decimal price)
        {
            var usc = new CultureInfo("en-us");
            return price.ToString("C2", usc);
        }

        public static string FormatPLPrice(decimal price)
        {
            var plc = new CultureInfo("pl-pl");
            return price.ToString("C2", plc);
        } 

        public override string ToString()
        {
            //return base.ToString() + "Name=" + Name + ", IsSweet=" + IsSweet +", Price=" + Price.ToString("F2") + " zl, UsdPrice=" + UsdPrice.ToString("F2") + " USD";
            return "Fruit Name=" + Name + ", IsSweet=" + IsSweet +", Price=" + FormatPLPrice(Price) + ", UsdPrice=" + FormatUsdPrice(UsdPrice) + " USD";
        }
    }
}
