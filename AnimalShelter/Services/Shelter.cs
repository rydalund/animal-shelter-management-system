using System;
using AnimalShelter.Models;

namespace AnimalShelter.Services;

public class Shelter
{
    private readonly List<Animal> _animals = [];
    public int MaxCapacity { get; }
    public int CurrentCapacity => MaxCapacity - _animals.Count;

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
    public Animal? GetAnimalById(int id) => _animals.SingleOrDefault(a => a.ID == id);

    public bool RegisterAnimal(int id, string name, string species, Sex sex, int age)
    {
        if (CurrentCapacity <= 0 || GetAnimalById(id) is not null)
        {
            return false;
        }
        _animals.Add(new Animal(id, name, species, sex, age));
        return true;
    }

    public bool AdoptAnimal(int id)
    {
        var animal = GetAnimalById(id);
        return animal is not null && _animals.Remove(animal);
    }
}
