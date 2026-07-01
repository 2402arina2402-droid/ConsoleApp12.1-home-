namespace ConsoleApp12._1_home_
{
    internal class Program
    {
        delegate string Rainbow(string color);
        delegate bool CheckPin(string pin);

        // task 2
        class Backpack
        {
            public string Color;
            public string Brand;
            public string Fabric;
            public double Weight;
            public int Volume;

            List<string> items = new List<string>();

            public event Action Added;
            public event Action Removed;
            public event Action Changed;

            public void SetInfo(string color, string brand, string fabric, double weight, int volume)
            {
                Color = color;
                Brand = brand;
                Fabric = fabric;
                Weight = weight;
                Volume = volume;
            }

            public void AddItem(string item)
            {
                if (items.Count >= Volume)
                    throw new Exception("Backpack is full!");

                items.Add(item);

                if (Added != null)
                    Added();
            }

            public void RemoveItem(string item)
            {
                items.Remove(item);

                if (Removed != null)
                    Removed();
            }

            public void ChangeVolume(int volume)
            {
                if (volume < items.Count)
                    throw new Exception("Volume is too small!");

                Volume = volume;

                if (Changed != null)
                    Changed();
            }

            public void Show()
            {
                Console.WriteLine("Items:");

                foreach (string item in items)
                    Console.WriteLine(item);
            }
        }
        static void Main(string[] args)
        {
            // task 1
            Rainbow rgb = delegate (string color)
            {
                switch (color.ToLower())
                {
                    case "red":
                        return "255,0,0";
                    case "orange":
                        return "255,165,0";
                    case "yellow":
                        return "255,255,0";
                    case "green":
                        return "0,255,0";
                    case "blue":
                        return "0,0,255";
                    case "indigo":
                        return "75,0,130";
                    case "violet":
                        return "238,130,238";
                    default:
                        return "Unknown color";
                }
            };

            Console.WriteLine(rgb("red"));
            Console.WriteLine(rgb("green"));
            Console.WriteLine(rgb("blue"));

            // task 2
            Backpack backpack = new Backpack();

            backpack.Added += delegate ()
            {
                Console.WriteLine("Item added.");
            };

            backpack.Removed += delegate ()
            {
                Console.WriteLine("Item removed.");
            };

            backpack.Changed += delegate ()
            {
                Console.WriteLine("Backpack changed.");
            };

            backpack.SetInfo("Black", "Nike", "Fabric", 1.2, 3);

            backpack.AddItem("Book");
            backpack.AddItem("Laptop");

            backpack.Show();

            backpack.RemoveItem("Book");

            backpack.ChangeVolume(5);


            // task 3
            int[] numbers = { 7, 14, 21, 5, 9, 35, 49 };

            Func<int[], int, int> count =
                (arr, value) => arr.Count(x => x % value == 0);

            Console.WriteLine(count(numbers, 7));
            Console.WriteLine(count(numbers, 5));
            Console.WriteLine(count(numbers, 3));


            // task 4
            int[] numberss = { -5, -2, 0, 4, 8, 10, 15, 22 };

            Func<int[], int, int, int> range =
                (arr, min, max) => arr.Count(x => x >= min && x <= max);

            Console.WriteLine(range(numberss, 1, 20));
            Console.WriteLine(range(numberss, -10, 0));


            // task 5
            int[] numbersss =
            {
                -3,-5,-3,-8,4,5,-8,-1
            };

            Func<int[], int[]> uniqueNegative = arr => arr.Where(x => x < 0).Distinct().ToArray();

            int[] result = uniqueNegative(numbers);

            foreach (int i in result)
                Console.WriteLine(i);


            // task 6
            Func<string, string, int> countWord =
               (text, word) =>
               {
                   int count = 0;

                   string[] words = text.Split(' ');

                   foreach (string w in words)
                   {
                       if (w.ToLower() == word.ToLower())
                           count++;
                   }

                   return count;
               };

            string text =
                "cat dog cat bird cat";

            Console.WriteLine(countWord(text, "cat"));
            Console.WriteLine(countWord(text, "dog"));


            // task 7
            double balance = 1000;

            CheckPin check = delegate (string pin)
            {
                return pin == "1234";
            };

            Action<double> showBalance =
                money =>
                {
                    Console.WriteLine($"Balance: {money}");
                };

            Action<double> withdraw =
                money =>
                {
                    if (money <= balance)
                    {
                        balance -= money;
                        Console.WriteLine($"Withdraw: {money}");
                    }
                    else
                    {
                        Console.WriteLine("Not enough money.");
                    }
                };

            Console.WriteLine(check("1234"));
            Console.WriteLine(check("1111"));

            showBalance(balance);

            withdraw(300);

            showBalance(balance);

            withdraw(1000);

            showBalance(balance);
        }
    }
}
