using System.Globalization;

Random rnd = new Random();          
int gamesPlayed = 0, wins = 0;
string again;

do
{
    // ВНУТРИ тела do: свежее КАЖДЫЙ раунд
    int secret = rnd.Next(1, 101);
    int attempts = 0;
    bool won = false;

    while (attempts < 7)
    {
        Console.WriteLine("Try num: ");        
        if (!int.TryParse(Console.ReadLine(), out int num))
        {
            Console.WriteLine("not a number");
            continue;
        }
        attempts++;


        if(num == secret)
        {
            Console.WriteLine("victory");
            won = true;
            break;
        }
        else if(num > secret)
        {
            Console.WriteLine("Too high, go lower");
        }
        else Console.WriteLine("Too low, go higher");
    }

    gamesPlayed++;
    if (won) wins++;

    Console.Write("Play again? (y/n): ");
    again = Console.ReadLine()?.Trim().ToLower() ?? "n";
} while (again == "y");

Console.WriteLine($"Games: {gamesPlayed}, wins: {wins}");
