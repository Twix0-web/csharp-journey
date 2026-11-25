using System;

Console.Write("Write 1st num: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Write 2nd num: ");
double num2 = double.Parse(Console.ReadLine());

Console.Write("Write operation: (+), (-), (*),(/): ");
string operation = Console.ReadLine();

if (operation == "+")
{
    Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
}
else if (operation == "-")
{    
    Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
}
else if (operation == "*")
{    
    Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
}
else if (operation == "/")
{   
    if (num2 != 0)
    {
        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");    
    } 
    else
        Console.WriteLine("Division by zero");
    
}
else
    Console.WriteLine("Unknown Operation");