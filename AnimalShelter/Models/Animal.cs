namespace AnimalShelter.Models;

public class Animal
{   
    public int Id { get; }
    public string Name { get; set; }
    public string Species { get; set; }
    public Sex Sex { get; set; }
    public int Age { get; set; }
    
    public Animal(int id, string name, string species, Sex sex, int age)
    {
        Id = id;
        Name = name;
        Species = species;
        Sex = sex;
        Age = age;
    }
}