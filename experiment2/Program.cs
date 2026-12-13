using System;

Random rnd = new Random();
int gamesPlayed = 0, wins = 0;
string again;


do
{
    int secret = rnd.Next(1, 101);
    int attempts = 0;
    bool won = false;
    
    while(attempts < 7)
    {
        Console.WriteLine("Try num: ");
        if (!int.TryParse(Console.ReadLine(), out int num))
        {
            Console.WriteLine("not a num");   
            continue; 
        }

        attempts++;

        if (num == secret)
        {
            Console.WriteLine("win");
            won = true;
            break;
        }
        else if (num < secret)
        {
            Console.WriteLine("to low, go up");
        }
        else Console.WriteLine("to hight, go down");
    }

    gamesPlayed++;
    if (won) wins++;

    Console.WriteLine("try again (y/n): ");
    again = Console.ReadLine()?.Trim().ToLower() ?? "n";
}while(again == "y");

Console.WriteLine($"Games: {gamesPlayed}, wins: {wins}");
