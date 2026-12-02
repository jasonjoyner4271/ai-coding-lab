using System;

Console.WriteLine("AI Code Evaluation - Challenge 1");

int result = GetInt("Enter a number between 0 and 100:");

Console.WriteLine($"Accepted value: {result}");

// AI-generated method to evaluate
static int GetInt(string message)
{
    int number;

    do
    {
        Console.WriteLine(message);
    }
    while (!int.TryParse(Console.ReadLine(), out number)
        || (number < 0 || number > 100));

    return number;
}