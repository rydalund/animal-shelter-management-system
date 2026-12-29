using System;
using AnimalShelter.Models;
using AnimalShelter.Services;

namespace AnimalShelter.Tests;

public class ShelterTests
{
    [Fact]
    public void Constructor_ValidCapacity_StartsEmpty()
    {
        var shelter = new Shelter(10);

        Assert.Equal(10, shelter.MaxCapacity);
        Assert.Equal(10, shelter.AvailableCapacity);
        Assert.Equal(0, shelter.AnimalCount);
        Assert.Empty(shelter.GetAnimals());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ZeroOrNegativeCapacity_ThrowsArgumentOutOfRangeException(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Shelter(capacity));
    }

    [Fact]
    public void RegisterAnimal_AvailableSpace_AddsAnimal()
    {
        var shelter = new Shelter(2);
        var result = shelter.RegisterAnimal("Fido", "Dog", Sex.Male, 3, id: 7);

        Assert.True(result);
        var animal = Assert.Single(shelter.GetAnimals());
        Assert.Equal(7, animal.Id);
        Assert.Equal("Fido", animal.Name);
        Assert.Equal("Dog", animal.Species);
        Assert.Equal(Sex.Male, animal.Sex);
        Assert.Equal(3, animal.Age);
        Assert.Equal(1, shelter.AnimalCount);
        Assert.Equal(1, shelter.AvailableCapacity);
    }

    [Theory]
    [InlineData(1, 2)] // Full capacity
    [InlineData(2, 1)] // Duplicate ID
    public void RegisterAnimal_FullOrDuplicateId_ReturnsFalse(int capacity, int newId)
    {
        var shelter = new Shelter(capacity);
        shelter.RegisterAnimal("Pluto", "Dog", Sex.Male, 2, id: 1);

        var result = shelter.RegisterAnimal("Max", "Cat", Sex.Male, 2, id: newId);

        Assert.False(result);
        var animal = Assert.Single(shelter.GetAnimals());
        Assert.Equal("Pluto", animal.Name);
    }

    [Fact]
    public void RegisterAnimal_NoId_AddsAnimalIdAndSkipsUsedId()
    {
        var shelter = new Shelter(2);
        shelter.RegisterAnimal("Pluto", "Dog", Sex.Male, 2, id: 1);

        shelter.RegisterAnimal("Max", "Cat", Sex.Male, 2);

        Assert.Equal("Max", shelter.GetAnimalById(2)?.Name);
    }

    [Theory]
    [InlineData("   ", "Dog")]
    [InlineData("Ebba", "")]
    public void RegisterAnimal_BlankText_ThrowsArgumentException(string name, string species)
    {
        var shelter = new Shelter(1);

        Assert.Throws<ArgumentException>(() =>
            shelter.RegisterAnimal(name, species, Sex.Female, 3));
        Assert.Empty(shelter.GetAnimals());
    }

    [Theory]
    [InlineData(Sex.Male, -1, 1)]  // Negative age
    [InlineData((Sex)999, 3, 1)]   // Unknown sex
    [InlineData(Sex.Male, 3, -1)]  // Negative ID
    public void RegisterAnimal_ValueOutOfRange_Throws(Sex sex, int age, int id)
    {
        var shelter = new Shelter(1);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            shelter.RegisterAnimal("Fido", "Dog", sex, age, id));
        Assert.Empty(shelter.GetAnimals());
    }

    [Fact]
    public void GetAnimalById_UnknownId_ReturnsNull()
    {
        var shelter = new Shelter(1);

        var animal = shelter.GetAnimalById(999);

        Assert.Null(animal);
    }

    [Fact]
    public void AdoptAnimal_ExistingId_RemovesAnimal()
    {
        var shelter = new Shelter(1);
        shelter.RegisterAnimal("Fido", "Dog", Sex.Male, 3, id: 1);

        var result = shelter.AdoptAnimal(1);

        Assert.True(result);
        Assert.Empty(shelter.GetAnimals());
        Assert.Equal(1, shelter.AvailableCapacity);
    }

    [Fact]
    public void AdoptAnimal_UnknownId_ReturnsFalse()
    {
        var shelter = new Shelter(1);

        var result = shelter.AdoptAnimal(999);

        Assert.False(result);
    }

    // Ensures that callers cannot bypass capacity and ID checks
    // by adding animals through the list returned by GetAnimals().
    [Fact]
    public void GetAnimals_AddThroughReturnedList_Throws()
    {
        var shelter = new Shelter(1);
        var animals = (IList<Animal>)shelter.GetAnimals();

        Assert.Throws<NotSupportedException>(() =>
            animals.Add(new Animal(1, "Bella", "Dog", Sex.Female, 3)));
    }
}
