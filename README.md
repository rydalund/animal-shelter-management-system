# 🐾 ShelterManager

An Animal Shelter Management System built with C# and .NET.

![Status](https://img.shields.io/badge/Status-In%20Development-yellow)
![Language](https://img.shields.io/badge/Language-C%23-blue)
![Framework](https://img.shields.io/badge/Framework-.NET-purple)

## 📖 About the Project

ShelterManager is a collaborative learning project developed
by a group of four students studying fullstack development
with C# and .NET.

The purpose of this project is to gain practical experience
with the programming concepts covered during our course
by applying them to a real-world application.

The application starts as a simple console-based animal
shelter management system and will gradually evolve as
we introduce more advanced functionality, programming
concepts and architectural patterns.

Our main goal is not only to build a working application,
but also to understand why and when different programming
concepts should be used.

## 🎯 Project Goals

- Apply theoretical programming knowledge in practice.
- Improve our understanding of C# and .NET.
- Develop maintainable and testable code.
- Learn to collaborate on a shared codebase.
- Practise Git and GitHub workflows.
- Gain experience with Agile development and Scrum.
- Gradually introduce more advanced software architecture.
- Learn from each other's experience and approaches.

## 🐶 Features

### Sprint 1 – Basic Prototype

- [ ] Interactive console menu
- [ ] Display animals in the shelter
- [ ] Register new animals
- [ ] Adopt available animals
- [ ] Manage shelter capacity
- [ ] Validate user input

### Planned Features

- [ ] Different animal types and individual requirements
- [ ] Animal searching and filtering
- [ ] Animal health management
- [ ] Adoption fees and history
- [ ] Feeding schedules
- [ ] Veterinary appointments
- [ ] Shelter statistics
- [ ] Data persistence
- [ ] AI-powered adoption assistant

### Potential Future Extensions

- ASP.NET Core Web API
- Database integration
- Web-based user interface
- User authentication and authorization
- Fullstack application deployment

## 🛠️ Technologies

### Current Technologies

| Technology | Purpose |
| --- | --- |
| C# | Primary programming language |
| .NET | Application framework |
| Console | Initial user interface |
| Git | Version control |
| GitHub | Collaboration and repository hosting |
| xUnit | Unit testing |
| Markdown | Project documentation |
| Mermaid | UML diagrams and visualization |

### Planned Technologies

- Microsoft.Extensions.DependencyInjection
- .NET Generic Host
- Microsoft.Extensions.AI
- LM Studio / Ollama
- ASP.NET Core

## 📚 Learning Objectives

Throughout the project, we aim to practise the following
concepts from our course.

### C# Fundamentals

- Variables and data types
- Classes and objects
- Fields and properties
- Constructors and methods
- Collections
- Loops and conditional statements
- Enums and tuples
- LINQ
- DateTime
- Exception and null handling

### Object-Oriented Programming

- Encapsulation
- Inheritance
- Polymorphism
- Abstract classes
- Interfaces
- SOLID principles

### Design Patterns and Architecture

- Factory pattern
- Builder pattern
- Strategy pattern
- Observer pattern
- Adapter pattern
- Decorator pattern
- Facade pattern
- Dependency injection
- Application architecture

### Testing and Collaboration

- Unit testing with xUnit
- Debugging
- Git branching
- Pull requests and code reviews
- Merge conflict resolution
- UML class diagrams
- XML documentation
- CI/CD

## 🏗️ Application Architecture

The initial application separates user interaction from
business logic to make the code easier to maintain,
test and extend.

### Sprint 1 Class Diagram

```mermaid
classDiagram
    direction TB

    class Program {
        +Main(string[] args) void
    }

    class ConsoleMenu {
        -Shelter shelter
        +ConsoleMenu(Shelter shelter)
        +Run() void
        -ShowMenu() void
        -ShowAnimals() void
        -AdoptAnimal() void
        -RegisterAnimal() void      
        -ShowCapacity() void
        +Exit() void
    }

    class Shelter {
        -List~Animal~ animals
        +int MaxCapacity
        +int AnimalCount
        +int AvailableCapacity
        +Shelter(int maxCapacity)
        +GetAnimals() IReadOnlyList~Animal~
        +GetAnimalById(int id) Animal?
        +RegisterAnimal(string name, string species, Sex Sex, int age) bool
        +AdoptAnimal(int id) bool
    }

    class Animal {
        +int Id
        +string Name
        +string Species
        +Sex Sex
        +int Age
        +Animal(int id, string name, string species, enum Sex, int age)
    }

    class Sex {
        <<enumeration>>
        Male
        Female
    }

    Program ..> ConsoleMenu : creates
    Program ..> Shelter : creates
    ConsoleMenu --> Shelter : uses
    Shelter "1" o-- "0..*" Animal : manages
    Animal ..> Sex : uses
```

### Class Responsibilities

| Class | Responsibility |
| --- | --- |
| Program | Application entry point and initialization |
| ConsoleMenu | User interaction and navigation |
| Shelter | Animal management and business logic |
| Animal | Represents an individual animal |
| `Sex` | Enumeration of supported animal sex values |


### Sequence Diagram – Animal Registration

The following sequence diagram illustrates how the user interface, business logic and data model interact when registering a new animal in the shelter.

```mermaid
sequenceDiagram
    actor User
    participant ConsoleMenu
    participant Shelter
    participant Animal

    User->>ConsoleMenu: Select register animal
    ConsoleMenu->>User: Ask for animal details
    User->>ConsoleMenu: Enter name, species, sex and age
    ConsoleMenu->>Shelter: RegisterAnimal(name, species, sex, age)

    Shelter->>Shelter: Check capacity and validate data

    alt Space available and valid data
        Shelter->>Animal: Create animal with unique ID
        Animal-->>Shelter: Animal instance
        Shelter->>Shelter: Add animal to collection
        Shelter-->>ConsoleMenu: true
        ConsoleMenu-->>User: Registration successful
    else Shelter full or invalid data
        Shelter-->>ConsoleMenu: false
        ConsoleMenu-->>User: Registration failed
    end
```

This interaction demonstrates the separation of responsibilities:

- **ConsoleMenu:** Collects user input and displays the result.
- **Shelter:** Validates animal data, checks capacity, generates a unique ID and manages the animal collection.
- **Animal:** Represents the newly registered animal.

The business logic remains independent of the user interface, allowing shelter operations to be tested independently using xUnit.


## 📁 Planned Project Structure

```text
ShelterManager/
├── ShelterManager.sln
├── README.md
├── .gitignore
│
├── ShelterManager.Console/
│   ├── Program.cs
│   ├── Models/
│   │   └── Animal.cs
│   │   └── Sex.cs
│   ├── Services/
│   │   └── Shelter.cs
│   └── UI/
│       └── ConsoleMenu.cs
│
└── ShelterManager.Tests/
    └── ShelterTests.cs
```

The project structure will evolve throughout development
as new functionality and architectural concepts are introduced.

## 🚀 Getting Started

### Prerequisites

- .NET SDK (version agreed upon by the team)
- Git
- An IDE or code editor, such as Visual Studio,
  JetBrains Rider or Visual Studio Code

### Installation

Clone the repository:

```bash
git clone <repository-url>
```

Navigate to the repository:

```bash
cd ShelterManager
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project ShelterManager.Console
```

Run the unit tests:

```bash
dotnet test
```

## 💻 Example Console Interface

The following demonstrates the intended interface
for our initial prototype.

```text
================================
     HAPPY PAWS ANIMAL SHELTER
================================

Animals in shelter: 4 / 10
Available spaces: 6

What would you like to do?

[1] View all animals
[2] Adopt an animal
[3] Register an animal
[4] View shelter capacity
[0] Exit

Enter your choice:
```

## 📋 Project Management

We follow a lightweight Scrum approach using
one-week development sprints.

GitHub Issues and GitHub Projects are used to manage
our product backlog, sprint backlog and development tasks.

### Development Roadmap

| Sprint | Focus |
| --- | --- |
| Sprint 1 | Basic console application |
| Sprint 2 | Object-oriented programming |
| Sprint 3 | Testing and design patterns |
| Sprint 4 | Architecture and data persistence |
| Sprint 5 | Extended shelter functionality |
| Sprint 6 | Optional AI integration |

The roadmap is flexible and may change depending on
our progress, available time and learning objectives.

## 🤝 Collaboration

We use a feature branch workflow to collaborate
on the project.

### Development Workflow

1. Select an issue from the sprint backlog.
2. Pull the latest version of the main branch.
3. Create a new feature branch.
4. Implement and test the feature.
5. Commit and push your changes.
6. Create a pull request.
7. Request a code review from another team member.
8. Merge the approved pull request into main.

### Branch Naming Conventions

```text
feature/animal-model
feature/console-menu
feature/animal-registration
feature/adoption-system

bugfix/invalid-user-input

refactor/shelter-service

docs/update-readme
```

### Commit Message Examples

```text
feat: add animal registration
fix: prevent adoption of invalid animal ID
refactor: separate console and business logic
test: add shelter capacity tests
docs: update class diagram
```

## ✅ Definition of Done

A feature is considered complete when:

- All acceptance criteria are fulfilled.
- The application builds successfully.
- The functionality has been tested.
- Relevant unit tests pass.
- Invalid input is handled appropriately.
- The code has been reviewed by another team member.
- Relevant documentation has been updated.
- The pull request has been merged into main.
- The developer understands and can explain the code.

## 👥 Development Team

| Developer | GitHub |
| --- | --- |
| Magnus Quist | @rydalund |
| Marie Hellström | @TKTsunamiMH |
| Nikita Pavlenko  | @iamnotmykita |
| Salama Mohammed | @salama-awad-ds-net |

All team members participate in development, planning,
testing, code reviews and architectural discussions.

## 📌 Project Status

🚧 Currently in development – Sprint 1.

This is an educational project that will continue to
evolve throughout our fullstack development course.

---

Built collaboratively as part of our learning journey
in C# and .NET.

