using System;
using System.Collections.Generic;

Dictionary<string, int> dogTreats =
    new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

dogTreats.Add("Angel", 3);
dogTreats.Add("Molly", 5);

// Update Angel's treat count
dogTreats["Angel"] += 2;

// Add another dog
dogTreats.Add("Max", 4);

// Display all dogs and their treat counts
foreach (KeyValuePair<string, int> dog in dogTreats)
{
    Console.WriteLine($"{dog.Key}: {dog.Value}");
}

while (true)
{
    Console.WriteLine("Enter a new dog's name or type 'exit':");
    string? newDog = Console.ReadLine();

    if (newDog == null || newDog.ToLower() == "exit")
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(newDog))
    {
        Console.WriteLine("Please enter a valid name.");
    }

    else if (dogTreats.TryGetValue(newDog, out int treats))
    {
        Console.WriteLine($"{newDog} already exists and has {treats} treats.");

        int additionalTreats = GetInt(0, 100,
            $"How many additional treats did {newDog} receive?");

        dogTreats[newDog] += additionalTreats;

        Console.WriteLine($"{newDog} now has {dogTreats[newDog]} treats.");
    }
    else
    {
        int initialTreats = GetInt(0, 100,
            $"How many treats did {newDog} receive?");

        dogTreats.Add(newDog, initialTreats);

        Console.WriteLine($"{newDog}: {initialTreats} has been added.");
    }

}

foreach (KeyValuePair<string, int> dog in dogTreats)
{
    Console.WriteLine($"{dog.Key}: {dog.Value}");
}

static int GetInt(int min, int max, string message)
{
    Console.WriteLine(message);
    string? numTreats = Console.ReadLine();

    int validationInt = 0;

    while (!Int32.TryParse(numTreats, out validationInt)
        || validationInt < min
        || validationInt > max)
    {
        Console.WriteLine($"Please enter a number between {min} and {max}. Try again.");
        numTreats = Console.ReadLine();
    }

    return validationInt;
}