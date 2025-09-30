namespace task_04
{
    class Item
    {
        public string Name { get; }
        public long Quantity { get; set; }

        public Item(string name, long quantity)
        {
            Name = name;
            Quantity = quantity;
        }
    }
    abstract class BagItem
    {
        public string Type { get; protected set; }
        public List<Item> Items { get; } = new List<Item>();
        public long Total => Items.Sum(i => i.Quantity);

        public void AddItem(string name, long quantity)
        {
            var existing = Items.FirstOrDefault(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
                existing.Quantity += quantity;
            else
                Items.Add(new Item(name, quantity));
        }
    }

    class Gold : BagItem
    {
        public Gold() => Type = "Gold";
    }

    class Gem : BagItem
    {
        public Gem() => Type = "Gem";
    }

    class Cash : BagItem
    {
        public Cash() => Type = "Cash";
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            long bagCapacity = long.Parse(Console.ReadLine());
            string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Gold gold = new Gold();
            Gem gems = new Gem();
            Cash cash = new Cash();

            long totalGold = 0, totalGems = 0, totalCash = 0;
            long currentBag = 0;

            for (int i = 0; i < input.Length; i += 2)
            {
                string name = input[i];
                if (!long.TryParse(input[i + 1], out long quantity))
                    continue;

                string lowerName = name.ToLower();

                if (lowerName == "gold")
                {
                    if (currentBag + quantity > bagCapacity) continue;
                    gold.AddItem("Gold", quantity);
                    totalGold += quantity;
                    currentBag += quantity;
                }
                else if (name.Length >= 4 && lowerName.EndsWith("gem"))
                {
                    if (currentBag + quantity > bagCapacity) continue;
                    if (totalGems + quantity > totalGold) continue;
                    gems.AddItem(name, quantity);
                    totalGems += quantity;
                    currentBag += quantity;
                }
                else if (name.Length == 3)
                {
                    if (currentBag + quantity > bagCapacity) continue;
                    if (totalCash + quantity > totalGems) continue;
                    cash.AddItem(name, quantity);
                    totalCash += quantity;
                    currentBag += quantity;
                }
            }

            List<BagItem> bagItems = new List<BagItem>();
            if (gold.Total > 0) bagItems.Add(gold);
            if (gems.Total > 0) bagItems.Add(gems);
            if (cash.Total > 0) bagItems.Add(cash);

            foreach (var type in bagItems.OrderByDescending(b => b.Total))
            {
                Console.WriteLine($"<{type.Type}> ${type.Total}");
                foreach (var item in type.Items
                            .OrderByDescending(i => i.Name)
                            .ThenBy(i => i.Quantity))
                {
                    Console.WriteLine($"##{item.Name} - {item.Quantity}");
                }
            }
        }
    }
}
