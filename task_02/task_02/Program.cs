namespace task_02
{
    public enum Season
    {
        Autumn = 1,
        Spring,
        Winter,
        Summer,
    }
    public enum Sale
    {
        Vip = 20,
        Twice = 10,
        None = 0
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter info:");
            string input = Console.ReadLine()!;
            string[] arr = input.Split();
            if(arr.Length == 3)
            {
                float PriceOfDay = float.Parse(arr[0]);
                int CountOfDay = int.Parse(arr[1]);

                if (PriceOfDay < 0.01f || PriceOfDay > 1000f)
                {
                    Console.WriteLine("Invalid price per day!");
                    return;
                }

                if (CountOfDay < 1 || CountOfDay > 1000)
                {
                    Console.WriteLine("Invalid number of days!");
                    return;
                }
                if (!Enum.TryParse<Season>(arr[2], true, out Season season))
                {
                    Console.WriteLine("Invalid season!");
                    return;
                }
                PriceCalculator pr = new PriceCalculator(PriceOfDay, CountOfDay, season);
                pr.Calculator();
            }
            else if(arr.Length ==4)
            {
                float PriceOfDay = float.Parse(arr[0]);
                int CountOfDay = int.Parse(arr[1]);

                if (PriceOfDay < 0.01f || PriceOfDay > 1000f)
                {
                    Console.WriteLine("Invalid price per day!");
                    return;
                }

                if (CountOfDay < 1 || CountOfDay > 1000)
                {
                    Console.WriteLine("Invalid number of days!");
                    return;
                }
                if (!Enum.TryParse<Season>(arr[2], true, out Season season))
                {
                    Console.WriteLine("Invalid season!");
                    return;
                }
                
                if (!Enum.TryParse<Sale>(arr[3], true, out Sale sale))
                {
                    Console.WriteLine("Invalid sale!");
                    return;
                }
                PriceCalculator pr = new PriceCalculator(PriceOfDay, CountOfDay, season, sale);
                pr.Calculator();
            }
            
            
        }
    }
}
