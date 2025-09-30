using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_02
{
    class PriceCalculator
    {
        public float PriceOfday { get; set; }
        public int CountOfDay { get; set; }
        public Season season { set; get; }
        public Sale sale { set; get; }
        public PriceCalculator(float priceOfday, int countOfDay, Season season, Sale sale = Sale.None)
        {
            PriceOfday = priceOfday;
            CountOfDay = countOfDay;
            this.season = season;
            this.sale = sale;
        }

        public void Calculator()
        {
            int seos = (int)season;
            float BasePrice = CountOfDay * PriceOfday* seos;
            int sal = (int)sale;
            float FinallPrice = BasePrice - (BasePrice * ((float)sal / 100));
            Console.WriteLine($"Price: {Math.Round(FinallPrice, 2)}");
        }
    }
}
