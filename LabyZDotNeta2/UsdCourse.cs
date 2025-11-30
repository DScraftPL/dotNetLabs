using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LabyZDotNeta2
{
    public class UsdCourse
    {
        public static decimal Current = 0;
        public static decimal resultvar;
        public async static Task<decimal> GetUsdCourseAsync()
        {
            var wc = new HttpClient();
            var response = await wc.GetAsync("https://api.nbp.pl/api/exchangerates/tables/a/?format=xml");
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException();
            XDocument doc = XDocument.Parse(await response.Content.ReadAsStringAsync());
            var midUsdValue = (from rate in doc.Descendants("Rate")
                               let code = rate.Element("Code")
                               let mid = rate.Element("Mid")
                               where code != null && code.Value == "USD"
                               where mid != null
                               select mid.Value).FirstOrDefault();
            //var midUsdValue = doc.Descendants("Rate")
            //    .Where(rate =>(string)rate.Element("Code") == "USD")
            //    .Select(rate => (string)rate.Element("Mid"))
            //    .FirstOrDefault();

            if (midUsdValue == null)
            {
                Console.WriteLine("Pobrana waluta była pusta! Zwaracam 1.");
                return 1;
            }

            if(decimal.TryParse(midUsdValue, CultureInfo.InvariantCulture, out resultvar))
            {
                Console.WriteLine("Konwersja waluty odbyła się poprawnie!");
                return resultvar;
            } else
            {
                Console.WriteLine("Nie udało się przekonwertować waluty! Zwracam 1. Wartość waluty: " + midUsdValue);
                return 1;
            }
        }
    }
}
