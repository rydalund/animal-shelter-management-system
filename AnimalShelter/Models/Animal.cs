namespace AnimalShelter.Models;

public class Animal
{   
    public int Id { get; private set;}
    public string Name { get; private set; }
    public string Species { get; private set; }
    public Sex Sex { get; private set; }
    public int Age { get; private set; }
    
    public Animal(int id, string name, string species, Sex sex, int age)
    {
        if (id < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID cannot be negative");
        }
        
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(species))
        {
            throw new ArgumentException("Species cannot be empty", nameof(species));
        }

        if (age < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative");
        }

        if (!Enum.IsDefined(typeof(Sex), sex))
        {
            throw new ArgumentOutOfRangeException(nameof(sex), "Sex must be a valid value");
        }
        
        Id = id;
        Name = name;
        Species = species;
        Sex = sex;
        Age = age;
    }
}