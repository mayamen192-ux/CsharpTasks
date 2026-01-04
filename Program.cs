namespace CsharpTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
               
               
                Console.WriteLine("Welcome to our system");
                Console.WriteLine("choose a services you need");
                Console.WriteLine("1. add two numbers");
                Console.WriteLine("2.find averge of list ");
                Console.WriteLine("3.check if input number is even or odd");
                
               

                int option = int.Parse(Console.ReadLine());
                
                switch (option)
                {
                    case 1:
                        Console.WriteLine("enter first number");
                        int number1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("enter second number");
                        int number2 = int.Parse(Console.ReadLine());
                        int result = number1 + number2;
                        Console.WriteLine("The sum is " + result);
                        break;




                    case 2:
                        Console.WriteLine("Enter how many numbers you need :");
                        int n = int.Parse(Console.ReadLine());
                        int[] numbers = new int[n];
                        for (int i = 0; i < n; i++)
                        {
                            Console.WriteLine("Enter the number: ");
                            numbers[i] = int.Parse(Console.ReadLine());
                        }
                        int sum = 0;
                        for (int i = 0; i < n; i++)
                        {
                            sum += numbers[i];

                        }
                        float average = (float)sum / n;
                        Console.WriteLine("The average of numbers is : " + average);
                        break;
                        case 3:
                        Console.WriteLine("Enter a number");
                        float number = float.Parse(Console.ReadLine());
                        if (number % 2 == 0)
                        {
                            Console.WriteLine("The number is even");
                        }
                        else
                        {
                            Console.WriteLine("The number is odd");
                        }

                        break;
                    default:
                        Console.WriteLine("invalid option");
                        break;
                }
                Console.WriteLine("Press any key to continue....");
                Console.ReadKey();
                Console.Clear();

            }
        }
    }
}