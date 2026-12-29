using System;
using AnimalShelter.Models;

namespace AnimalShelter.Services;

public class Shelter
{
    private readonly List<Animal> _animals = [];

    // This is used to generate a unique ID for each animal.
    // It will be replaced by a better ID generation strategy in the future.
    private int _nextId = 1;

    public int MaxCapacity { get; }
    public int AnimalCount => _animals.Count;
    public int AvailableCapacity => MaxCapacity - AnimalCount;

    public Shelter(int maxCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCapacity);
        MaxCapacity = maxCapacity;
    }

    public IReadOnlyList<Animal> GetAnimals() => _animals.AsReadOnly();

    /// <summary>
    /// Finds the animal with the given ID. IDs are expected to be unique.
    /// </summary>
    /// <param name="id">The ID of the animal to find.</param>
    /// <returns>The matching animal, or null if none is found.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if more than one animal has the same ID.
    /// </exception>
    public Animal? GetAnimalById(int id) => _animals.SingleOrDefault(a => a.Id == id);

    public bool RegisterAnimal(string name, string species, Sex sex, int age, int? id = null)
    {
        if (AvailableCapacity <= 0 || (id is not null && GetAnimalById(id.Value) is not null))
        {
            return false;
        }

        _animals.Add(new Animal(id ?? GetNextId(), name, species, sex, age));
        return true;
    }

    public bool AdoptAnimal(int id)
    {
        var animal = GetAnimalById(id);
        return animal is not null && _animals.Remove(animal);
    }

    // Skips IDs that are already in use. The whole ID generation strategy will be replaced in the future.
    private int GetNextId()
    {
        while (GetAnimalById(_nextId) is not null)
        {
            _nextId++;
        }

        return _nextId;
    }
}
