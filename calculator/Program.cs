using System.Collections.Concurrent;

namespace calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello ,Welcome to Calculator app\nPlease enter the first number :");
            float x = float.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the second number :");
            float y = float.Parse(Console.ReadLine());
            Console.WriteLine("Choose the opperation\n1.multiplication\n2.addition\n3.substraction\n4.division\n0.exit");
            float z;
            do
            {
                z = float.Parse(Console.ReadLine());
                switch (z)
                {
                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;
                    case 1:
                        Console.WriteLine($"the result is :{x * y}");
                        break;
                    case 2:
                        Console.WriteLine($"the result is :{x + y}");
                        break;
                    case 3:
                        Console.WriteLine($"the result is :{x - y}");
                        break;
                    case 4:
                        if (y== 0)
                        {
                            Console.WriteLine("divition can't be affected");
                        }
                        else 
                            Console.WriteLine($"the result is :{x / y}");
                        break;
                    default:
                        Console.WriteLine("please enter a valid option");
                        break;
                }
            } while (z!=0);



        }
    }
}
