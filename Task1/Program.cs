namespace Task1
{
    internal class Program
    {
        static char PrintTable()
        {
            Console.WriteLine("┌───────────────────── Main Menu ──────────────────────┐");
            Console.WriteLine("│ P - Print numbers                                    │");
            Console.WriteLine("│ A - Add a number                                     │");
            Console.WriteLine("│ M - Display mean of the numbers                      │");
            Console.WriteLine("│ S - Display the smallest numbaer                     │");
            Console.WriteLine("│ L - Display the largest number                       │");
            Console.WriteLine("│ F - Find a number                                    │");
            Console.WriteLine("│ C - Clear the whole list                             │");
            Console.WriteLine("│ W - swap                                             │");
            Console.WriteLine("│ O - Sort Asc                                         │");
            Console.WriteLine("│ D - Sort des                                         │");
            Console.WriteLine("│ Q - Quit                                             │");
            Console.WriteLine("└──────────────────────────────────────────────────────┘");
            char c = Convert.ToChar(Console.ReadLine());
            return char.ToUpper(c);

        }
        static void PrintNumbers(List<int> numbers)
        {
            if (numbers.Count == 0)
            {
                Console.WriteLine("the list is empty");
            }
            if (numbers.Count > 0)
            {
                Console.WriteLine("The numbers are:");
                Console.Write("[");
                for (int i = 0; i < numbers.Count; i++)
                {
                    Console.Write($"{numbers[i]} ");
                }
                Console.WriteLine("]");
            }
        }
        static void AddNumber(List<int> numbers, int a)
        {
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == a)
                {
                    Console.WriteLine("number already exists");
                    return;
                }
            }
            numbers.Add(a);
        }
        static void CalcMean(List<int> numbers)
        {
            double mean = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                mean += numbers[i];
            }
            Console.WriteLine($"Mean:{mean / numbers.Count}");
        }
        static void TheSmallest(List<int> numbers)
        {
            int Smaller = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] < Smaller)
                {
                    Smaller = numbers[i];
                }
            }
            Console.WriteLine($"the smallest number: {Smaller}");
        }
        static void TheLargest(List<int> numbers)
        {
            int Larger = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > Larger)
                {
                    Larger = numbers[i];
                }
            }
            Console.WriteLine($"the largest number: {Larger}");
        }
        static void FindNum(List<int> numbers)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == n)
                {
                    Console.WriteLine($"number {n} in index {i}");
                    break;
                }
            }
        }
        static void Clear(List<int> numbers)
        {
            numbers.Clear();
        }
        static void Swap(List<int> numbers)
        {
            Console.WriteLine("Enter the indexes you want to swap in line");
            int i = Convert.ToInt32(Console.ReadLine());
            int j = Convert.ToInt32(Console.ReadLine());
            int k = numbers[i];
            numbers[i] = numbers[j];
            numbers[j] = k;
        }
        static void SortAsc(List<int> numbers)
        {
            for (int i = 0; i < numbers.Count - 1; i++)
            {
                for (int j = i + 1; j < numbers.Count; j++)
                {
                    if (numbers[i] > numbers[j])
                    {
                        int k = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = k;
                    }
                }
            }
        }
        static void SortDes(List<int> numbers)
        {
            for (int i = 0; i < numbers.Count - 1; i++)
            {
                for (int j = i + 1; j < numbers.Count; j++)
                {
                    if (numbers[i] < numbers[j])
                    {
                        int k = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = k;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            bool flag = true;
            do
            {
                char c = PrintTable();
                switch (c)
                {
                    case 'P':
                        PrintNumbers(numbers);
                        break;
                    case 'A':
                        Console.WriteLine("Enter a number to add:");
                        int a = Convert.ToInt32(Console.ReadLine());
                        AddNumber(numbers, a);
                        break;
                    case 'M':
                        CalcMean(numbers);
                        break;
                    case 'S':
                        TheSmallest(numbers);
                        break;
                    case 'L':
                        TheLargest(numbers);
                        break;
                    case 'F':
                        FindNum(numbers);
                        break;
                    case 'C':
                        Clear(numbers);
                        break;
                    case 'W':
                        Swap(numbers);
                        break;
                    case 'O':
                        SortAsc(numbers);
                        break;
                    case 'D':
                        SortDes(numbers);
                        break;
                    case 'Q':
                        flag = false;
                        break;
                    default:
                        Console.WriteLine("invalid input");
                        break;
                }
            } while (flag);
        }
    }
}
