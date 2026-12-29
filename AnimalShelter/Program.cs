using AnimalShelter.Services;
using AnimalShelter.UI;

namespace AnimalShelter;

///short explaination of the code -- Salama
/// <summary>
/// Application entry point.
/// </summary>
public class Program
{
    public static void Main()
    {
        // Initialize the shelter with a fixed capacity and launch the console menu
        var shelter = new Shelter(maxCapacity: 10);
        var menu = new ConsoleMenu(shelter);
        menu.Start();
    }
}