using System;
using AnimalShelter.Models;
using AnimalShelter.Services;

namespace AnimalShelter.Tests;

public class ShelterTests
{
    [Fact]
    public void Constructor_ValidCapacity()
    {
        var shelter = new Shelter(10);

        Assert.Equal(10, shelter.MaxCapacity);
        Assert.Equal(10, shelter.CurrentCapacity);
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
     public void RegisterAnimal_AddsAnimal_AvailableSpace()
    {
        var shelter = new Shelter(2);
        var result = shelter.RegisterAnimal(1, "Fido", "Dog", Sex.Male, 3);

        Assert.True(result);
        var animal = shelter.GetAnimalById(1);
        Assert.Equal(1, animal?.Id);
        Assert.Equal("Fido", animal?.Name);
        Assert.Equal("Dog", animal?.Species);
        Assert.Equal(Sex.Male, animal?.Sex);
        Assert.Equal(3, animal?.Age);
        Assert.Equal(1, shelter.CurrentCapacity);
    }

    [Theory]
    [InlineData(1, 2)] // Full capacity
    [InlineData(2, 1)] // Duplicate ID
    public void RegisterAnimal_FullOrDuplicateId_ReturnsFalse(int capacity, int newId)
    {
        var shelter = new Shelter(capacity);
        shelter.RegisterAnimal(1, "Pluto", "Dog", Sex.Male, 2);
        var result = shelter.RegisterAnimal(newId, "Max", "Cat", Sex.Male, 2);

        Assert.False(result);
        var animal = Assert.Single(shelter.GetAnimals());
        Assert.Equal("Pluto", animal.Name);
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
        shelter.RegisterAnimal(1, "Fido", "Dog", Sex.Male, 3);
        var result = shelter.AdoptAnimal(1);

        Assert.True(result);
        Assert.Empty(shelter.GetAnimals());
        Assert.Equal(1, shelter.CurrentCapacity);
    }

    [Fact]
    public void AdoptAnimal_UnknownId_ReturnsFalse()
    {
        var shelter = new Shelter(1);
        var result = shelter.AdoptAnimal(999);

        Assert.False(result);
    }

    // Test that you can´t add animals through the list returned by GetAnimals().
    [Fact]
    public void GetAnimals_AddThroughReturnedList_ThrowsNotSupportedException()
    {
        var shelter = new Shelter(1);
        var animals = (IList<Animal>)shelter.GetAnimals();

        Assert.Throws<NotSupportedException>(() =>
            animals.Add(new Animal(1, "Bella", "Dog", Sex.Female, 3)));
    }

    // TODO: Enable when the Animal constructor validates name and species.
    [Theory(Skip = "Waiting for validation in Animal")]
    [InlineData("   ", "Dog")]
    [InlineData("Ebba", "")]
    public void RegisterAnimal_BlankText_Throws(string name, string species)
    {
        var shelter = new Shelter(1);

        Assert.Throws<ArgumentException>(() =>
            shelter.RegisterAnimal(1, name, species, Sex.Female, 3));
        Assert.Empty(shelter.GetAnimals());
    }

    // TODO: Enable when the Animal constructor validates sex and age.
    [Theory(Skip = "Waiting for validation in Animal")]
    [InlineData(Sex.Male, -1)]
    [InlineData((Sex)999, 3)]
    public void RegisterAnimal_ValueOutOfRange_Throws(Sex sex, int age)
    {
        var shelter = new Shelter(1);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            shelter.RegisterAnimal(1, "Fido", "Dog", sex, age));
        Assert.Empty(shelter.GetAnimals());
    }
}
