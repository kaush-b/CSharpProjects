using System.Collections;

namespace MathGame
{
    public class GameLogic
    {
        public List<string> GameHistory { get; set; } = new List<string>();

        public void Menu()
        {
            Console.WriteLine("Welcome to the Math Game!");
            Console.WriteLine("Choose operation:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Random Mode");
            Console.WriteLine("6. Game History");
            Console.WriteLine("7. Change Difficulty");
            Console.WriteLine("8. Exit");
        }

        public int MathOperation(int num1, int num2, char operation)
        {
            switch (operation)
            {
                case '+':
                    GameHistory.Add($"{num1} + {num2} = {num1 + num2}");
                    return num1 + num2;
                case '-':
                    GameHistory.Add($"{num1} - {num2} = {num1 - num2}");
                    return num1 - num2;
                case '*':
                    GameHistory.Add($"{num1} * {num2} = {num1 * num2}");
                    return num1 * num2;
                case '/':
                    while (num1 <= 0 || num1 > 100)
                    {
                        try
                        {
                            Console.WriteLine("Enter a number between 1 and 100 for division:");
                            num1 = Convert.ToInt32(Console.ReadLine());
                        }
                        catch (System.Exception)
                        {
                            // do nothing
                        }
                    }
                    while (num2 <= 0 || num2 > 100)
                    {
                        try
                        {
                            Console.WriteLine("Enter a number between 1 and 100 for division:");
                            num2 = Convert.ToInt32(Console.ReadLine());
                        }
                        catch (System.Exception)
                        {
                            // do nothing
                        }
                    }
                    GameHistory.Add($"{num1} / {num2} = {num1 / num2}");
                    return num1 / num2;
                default:
                    Console.WriteLine("Invalid operation.");
                    return 0;
            }
        }
    }
}