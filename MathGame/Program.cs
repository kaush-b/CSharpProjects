using System.Diagnostics;
using System.Net;
using MathGame;
GameLogic game = new GameLogic();
Random rand = new Random();
int num1;
int num2;
int userMenuChoice;
int score = 0;
bool gameOver = false;

DifficultyLevel difficulty = DifficultyLevel.Easy;

while (!gameOver)
{
    userMenuChoice = GetUserMenuChoice(game);
    num1 = rand.Next(1, 101);
    num2 = rand.Next(1, 101);

    switch (userMenuChoice)
    {
        case 1:
            score += await PerformOperation(game, num1, num2, '+', difficulty, score);
            break;
        case 2:
            score += await PerformOperation(game, num1, num2, '-', difficulty, score);
            break;
        case 3:
            score += await PerformOperation(game, num1, num2, '*', difficulty, score);
            break;
        case 4:
            while (num1 % num2 != 0)
            {
                num1 = rand.Next(1, 101);
                num2 = rand.Next(1, 101);
            }
            score += await PerformOperation(game, num1, num2, '/', difficulty, score);
            break;

        case 5:
            int numberOfQue = 99;
            Console.WriteLine("Enter number of questions you want to attempt");
            while (!int.TryParse(Console.ReadLine(), out numberOfQue) || numberOfQue < 1 || numberOfQue > 100)
            {
                Console.WriteLine("Invalid choice. Please select a number between 1 and 100.");
            }
            while (numberOfQue > 0)
            {
                int randOp = rand.Next(1, 101);

                if (randOp == 1)
                {
                    num1 = rand.Next(1, 101);
                    num2 = rand.Next(1, 101);
                    score += await PerformOperation(game, num1, num2, '+', difficulty, score);
                }
                else if (randOp == 2)
                {
                    num1 = rand.Next(1, 101);
                    num2 = rand.Next(1, 101);
                    score += await PerformOperation(game, num1, num2, '-', difficulty, score);
                }
                else if (randOp == 3)
                {
                    num1 = rand.Next(1, 101);
                    num2 = rand.Next(1, 101);
                    score += await PerformOperation(game, num1, num2, '*', difficulty, score);
                }
                else
                {
                    num1 = rand.Next(1, 101);
                    num2 = rand.Next(1, 101);
                    while (num1 % num2 != 0)
                    {
                        num1 = rand.Next(1, 101);
                        num2 = rand.Next(1, 101);
                    }
                    score += await PerformOperation(game, num1, num2, '/', difficulty, score);
                }
                numberOfQue--;
            }
            break;
        case 6:
            Console.WriteLine("Game History:");
            foreach (var operation in game.GameHistory)
            {
                Console.WriteLine($"{operation}");
            }
            break;
        case 7:
            difficulty = ChangeDifficulty();
            DifficultyLevel difficultyEnum = (DifficultyLevel)difficulty;
            Enum.IsDefined(typeof(DifficultyLevel), difficultyEnum);
            Console.WriteLine($"Difficulty changed to {difficultyEnum}. You now have {(int)difficultyEnum} seconds to answer each question.");
            break;
        case 8:
            gameOver = true;    
            Console.WriteLine($"Game Over! Your final score is {score} points.");
            break;
    }
}

static DifficultyLevel ChangeDifficulty()
{
    int userChoice = 0;
    Console.WriteLine("Select Difficulty Level:");
    Console.WriteLine("1. Easy");
    Console.WriteLine("2. Medium");
    Console.WriteLine("3. Hard");
    while (!int.TryParse(Console.ReadLine(), out userChoice) || userChoice < 1 || userChoice > 3)
    {
        Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
    }

    return userChoice switch
    {
        1 => DifficultyLevel.Easy,
        2 => DifficultyLevel.Medium,
        3 => DifficultyLevel.Hard,
        _ => DifficultyLevel.Easy
    };
}

static void DisplayMathGameQue(int num1, int num2, char operation)
{
    Console.WriteLine($"{num1} {operation} {num2} = ??");
}

static int GetUserMenuChoice(GameLogic game)
{
    int selection;
    game.Menu();

    while (true)
    {
        if (int.TryParse(Console.ReadLine(), out selection) && selection >= 1 && selection <= 8)
        {
            return selection;
        }

        Console.WriteLine("Invalid choice. Please select a number between 1 and 8.");
    }
}

static async Task<int?>GetUserResponse(DifficultyLevel difficulty)
{
    int timeoutMs = (int)difficulty * 1000;
    var sw = Stopwatch.StartNew();
    var inputTask = Task.Run(() => Console.ReadLine());
    var completed = await Task.WhenAny(inputTask, Task.Delay(timeoutMs));
    sw.Stop();

    if (completed == inputTask)
    {
        string? text = await inputTask;
        if (int.TryParse(text, out int result))
        {
            Console.WriteLine($"You answered in {sw.ElapsedMilliseconds / 1000.0:F2} seconds.");
            return result;
        }

        Console.WriteLine("Invalid input. Please enter a number.");
        return null;

    }
    else
    {
        Console.WriteLine($"Time's up! You had {timeoutMs / 1000} seconds to answer.");
        return null;
    }
}

static int ValidateAnswer(int result, int? userRespose, int score)
{
    if (result == userRespose)
    {
        Console.WriteLine("Correct! You earn 5 points.");
        score += 5;
    }
    else
    {
        Console.WriteLine($"Incorrect. The correct answer was {result}. You lose 2 points.");
    }
    return score;
}

static async Task<int> PerformOperation(GameLogic game, int num1, int num2, char operation, DifficultyLevel difficulty, int score)
{
    int result;
    int? userResponse;
    DisplayMathGameQue(num1, num2, operation);
    result = game.MathOperation(num1, num2, operation);
    userResponse = await GetUserResponse(difficulty);
    score += ValidateAnswer(result, userResponse, score);
    return score;
}

public enum DifficultyLevel
{
    Easy = 45,
    Medium = 30,
    Hard = 15
}