namespace ExceptionHandlingTask
{
    internal class Program
    {
        static void CheckVowels(string s)
        {
            if (!(s.Contains('a') || s.Contains('e') || s.Contains('i') || s.Contains('o') || s.Contains('u')))
            {
                throw new Exception("no vowels");
            }

        }
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            try
            {
                CheckVowels (s);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}


//            List<int> numbers = new List<int>();
//            bool flag = true;

//            do
//            {
//                Console.WriteLine("1:Enter Number\n2:Show list\n3:Exit");
//                int choice = Convert.ToInt32(Console.ReadLine());
//                switch (choice)
//                {
//                    case 1:
//                        Console.WriteLine("Enter Number");
//                        int number = Convert.ToInt32(Console.ReadLine());
//                        try
//                        {
//                            AddNumber(numbers, number);
//                        }
//                        catch (InvalidOperationException ex)
//                        {
//                            Console.WriteLine(ex.Message);
//                        }
//                        break;
//                    case 2:
//                        Console.Write("Numbers in the list:\n{ ");
//                        foreach (var num in numbers)
//                        {
//                            Console.Write($"{num} ");
//                        }
//                        Console.WriteLine("}");
//                        break;
//                    case 3:
//                        flag = false;
//                        break;
//                }
//            } while (flag);