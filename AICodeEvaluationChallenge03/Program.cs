using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 3");

List<string> deliveries = new List<string>
{
"Angel", "Molly", "ANGEL", "molly", "Max", "MAX"
};

Dictionary<string, int> results = CountTreats(deliveries);

foreach (KeyValuePair<string, int> dog in results)
{
    Console.WriteLine($"{dog.Key}: {dog.Value}");
}

static Dictionary<string, int> CountTreats(List<string> deliveries)
{
    Dictionary<string, int> counts =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    foreach (string name in deliveries)
    {
        if (counts.TryGetValue(name, out int currentCount))
        {
            counts[name] = currentCount + 1;
        }
        else
        {
            counts.Add(name, 1);
        }
    }

    return counts;
}