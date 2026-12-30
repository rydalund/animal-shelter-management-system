using System;
using AnimalShelter.Models;
using AnimalShelter.Services;

namespace AnimalShelter.UI;

/// <summary>
/// Handles user interaction and menu navigation for the Animal Shelter console application.
/// </summary>
public class ConsoleMenu
{
    private readonly Shelter _shelter;

    public ConsoleMenu(Shelter shelter)
    {
        _shelter = shelter;
    }

    /// <summary>
    /// Starts the main menu loop until the user chooses to exit.
    /// </summary>
    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("     HAPPY PAWS ANIMAL SHELTER");
            Console.WriteLine("================================");
            Console.WriteLine($"Animals in shelter: {_shelter.AnimalCount} / {_shelter.MaxCapacity}");
            Console.WriteLine($"Available spaces: {_shelter.AvailableCapacity}\n");

            Console.WriteLine("What would you like to do?");
            Console.WriteLine("[1] View all animals");
            Console.WriteLine("[2] Adopt an animal");
            Console.WriteLine("[3] Register an animal");
            Console.WriteLine("[4] View shelter capacity");
            Console.WriteLine("[0] Exit");
            Console.Write("\nEnter your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllAnimals();
                    break;
                case "2":
                    AdoptAnimal();
                    break;
                case "3":
                    RegisterAnimal();
                    break;
                case "4":
                    ViewCapacity();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Press any key to try again...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    /// <summary>
    /// Displays all animals currently registered in the shelter.
    /// </summary>
    private void ViewAllAnimals()
    {
        Console.Clear();
        Console.WriteLine("--- Animals in Shelter ---");

        var animals = _shelter.GetAnimals();

        if (animals.Count == 0)
        {
            Console.WriteLine("No animals registered yet.");
        }
        else
        {
            foreach (var animal in animals)
            {
                Console.WriteLine($"[{animal.Id}] {animal.Name} ({animal.Species}, {animal.Sex}, {animal.Age}y)");
            }
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    /// <summary>
    /// Prompts for an animal ID and attempts to adopt it from the shelter.
    /// </summary>
    private void AdoptAnimal()
    {
        Console.Clear();
        Console.WriteLine("--- Adopt an Animal ---");
        Console.Write("Enter animal ID to adopt: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            bool adopted = _shelter.AdoptAnimal(id);
            Console.WriteLine(adopted ? "✅ Animal adopted successfully!" : "❌ Animal not found.");
        }
        else
        {
            Console.WriteLine("Invalid ID. Please enter a number.");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    /// <summary>
    /// Collects animal details from the user, validates input, and registers the animal.
    /// </summary>
    private void RegisterAnimal()
    {
        Console.Clear();
        Console.WriteLine("--- Register New Animal ---");

        // Prevent registration if shelter capacity is full
        if (_shelter.AvailableCapacity <= 0)
        {
            Console.WriteLine("Shelter is full! Cannot register more animals.");
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
            return;
        }

        Console.Write("Name: ");
        string? name = Console.ReadLine();

        Console.Write("Species (e.g., Dog, Cat, Rabbit): ");
        string? species = Console.ReadLine();

        // Parse Sex enum safely (case-insensitive)
        Console.Write("Sex (Male/Female): ");
        string? sexInput = Console.ReadLine();
        if (!Enum.TryParse<Sex>(sexInput, ignoreCase: true, out var sex))
        {
            Console.WriteLine("Invalid sex. Please enter Male or Female.");
            Console.WriteLine("Registration failed. Press any key to return...");
            Console.ReadKey();
            return;
        }

        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid age. Please enter a number.");
            Console.WriteLine("Registration failed. Press any key to return...");
            Console.ReadKey();
            return;
        }

        try
        {
            bool registered = _shelter.RegisterAnimal(name ?? "", species ?? "", sex, age);
            Console.WriteLine(registered ? "✅ Animal registered successfully!" : "❌ Could not register animal.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Validation error: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    /// <summary>
    /// Displays current shelter occupancy and available spaces.
    /// </summary>
    private void ViewCapacity()
    {
        Console.Clear();
        Console.WriteLine("--- Shelter Capacity ---");
        Console.WriteLine($"Current animals: {_shelter.AnimalCount}");
        Console.WriteLine($"Maximum capacity: {_shelter.MaxCapacity}");
        Console.WriteLine($"Available spaces: {_shelter.AvailableCapacity}");
        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }
}