using System.Reflection.Metadata;
Console.Write("Bill amount: ");
decimal bill = decimal.Parse(Console.ReadLine());

Console.Write("Tip percent: ");
int percent = int.Parse(Console.ReadLine());

decimal  tip = bill * percent / 100;
decimal total = bill + tip;

Console.Write($"Bill: bill:{bill}, tip:{tip}, total:{total} ");
