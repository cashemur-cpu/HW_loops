using System.Runtime.Serialization.Formatters;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HW_loops
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Task 1
            int salarySum = 0;
            string userInput;
            for (int i = 0; ;)
            {
                Console.WriteLine($"Enter a #{i + 1} employee salary. For break and calculation press Enter");
                userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int salary))
                {
                    salarySum += salary;
                    i++;
                }
                else if (salarySum > 0 && string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine($"Average salary of your {i} employess is {salarySum / ((double)i):F2}");
                    break;
                }
                else
                {
                    Console.WriteLine("Next time enter a valid value");
                }
            }
            #endregion

            #region Task 2
            Console.WriteLine("Enter a triagle height");
            userInput = Console.ReadLine();

            if (int.TryParse(userInput, out int height))
            {
                for (int i = 0; i < height; i++)
                {

                    for (int j = 0; j < i; j++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("Enter a valid height");
            }
            #endregion

            #region Task 3
            Console.Write("Input a digit: ");
            if (int.TryParse(Console.ReadLine(), out int limit) && limit >= 2)
            {
                Console.WriteLine($"Prime from 1 to {limit}:");

                for (int j = 2; j <= limit; j++)
                {
                    bool isPrime = true;

                    for (int i = 2; i * i <= j; i++)
                    {
                        if (j % i == 0)
                        {
                            isPrime = false;
                            break;
                        }
                    }

                    if (isPrime)
                        Console.WriteLine(j);
                }
            }
            else
            {
                Console.WriteLine("Input a digit no less then 2");
            }
            #endregion

            #region Task 4
            Console.WriteLine("Enter a password");
            bool IsCorrectPassword = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            userInput = Console.ReadLine();
            if (userInput.Length >= 8)
            {
                for (int i = 0; i < userInput.Length; i++)
                {
                    if (Char.IsDigit(userInput[i]))
                    {
                        hasDigit = true;
                    }
                    else if (!Char.IsLetterOrDigit(userInput[i]))
                    {
                        hasSpecial = true;
                    }
                }
                if (hasDigit && hasSpecial)
                {
                    Console.WriteLine("success");
                }
                else
                    Console.WriteLine("Password should contain at least one digit and special symbol");

            }
            else
                Console.WriteLine("too short password");
            #endregion

            #region Task 5
            Console.WriteLine("Enter a value");
            userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int fibonachiBoard))
            {
                int a = 0, b = 1;
                int temp = 0;
                for (int i = 0; i <= fibonachiBoard; i++)
                {
                    Console.WriteLine(a);
                    temp = a + b;
                    a = b;
                    b = temp;
                }
            }
            #endregion

            #region Task 7

            Console.WriteLine("Enter a digit");
            userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int number))
            {
                for (int i = 1; i <= number; i++)
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        Console.Write($"{i}x{j}={i * j} ");
                    }
                    Console.WriteLine(" ");
                }

            }
            else
                Console.WriteLine("Wrong entered value");
            #endregion

            #region Task 8
            Console.WriteLine("Enter a Prime digit");
            userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int digit))
            {
                if (digit <= 1)
                {
                    Console.WriteLine($"Digit {digit} is not Prime");
                    return;
                }
                bool isPrime = true;

                for (int i = 2; i * i <= digit; i++)
                {
                    if (digit % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.WriteLine($"digit {digit} is prime");
                }
                else
                {
                    Console.WriteLine($"Digit {digit} is not Prime");
                }
            }
            else
            {
                Console.WriteLine("Wrong input");
            }
            #endregion
        }
    }
}
