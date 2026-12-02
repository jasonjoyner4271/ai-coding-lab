using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 2");

List<int> grades = new List<int> { 0, 100 };

double average = CalculateAverage(grades);

Console.WriteLine($"Average: {average:F2}");

static double CalculateAverage(List<int> grades)
{
    if (grades.Count == 0)
    {
        return 0;
    }

    double total = 0;

    foreach (int grade in grades)
    {
        total += grade;
    }

    return total / grades.Count;
}