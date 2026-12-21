# SafeZone

SafeZone is a desktop app that helps coordinate help during a disaster such as an earthquake, flood or wildfire. People in need send help requests, volunteers take on tasks, and a coordinator makes sure the most urgent requests are handled first.

It was built as an Object-Oriented Programming course project with **C# and Windows Forms**.

## What it does

- Citizens create help requests: **Medical**, **Shelter** or **Food**.
- Every request gets a **priority score**, and the list is always sorted so the most urgent request is on top.
- Volunteers see open requests and accept tasks.
- The coordinator assigns requests to volunteers, closes finished ones and opens a report with live counts.
- Bad input (for example an empty location or zero people) is rejected with a clear message instead of crashing the app.

## The three roles

| Role | What they can do |
|---|---|
| **Citizen** | Create requests and see their own requests with their status |
| **Volunteer** | See open requests, read the details, accept a task, see their own tasks |
| **Coordinator** | See the priority queue, assign a volunteer, mark requests resolved, open the report |

## Try it: demo accounts

The app starts with sample users and two sample requests, so you can test it right away.

| Role | Username | Password |
|---|---|---|
| Citizen | `ayse` | `1234` |
| Citizen | `mehmet` | `1234` |
| Volunteer | `ali` | `1234` |
| Volunteer | `zeynep` | `1234` |
| Coordinator | `admin` | `admin` |

On the login screen, pick the role that matches the account, otherwise login is refused.

## How to run

1. Install **Visual Studio** with the **.NET desktop development** workload (Windows only).
2. Clone or download this repository.
3. Open the `.sln` file in Visual Studio.
4. Press **F5** to build and run.

## How priority works

Each request type has its own formula. Having children involved adds a bonus.

| Type | Formula | Bonus if children involved |
|---|---|---|
| Medical | 50 + people × 5 | +20 |
| Shelter | 30 + people × 3 | +15 |
| Food | 20 + people × 2 | +10 |

Example: a Medical request for 4 people with children scores 50 + 4×5 + 20 = **90**.

## Request status

A request starts as **Open**, moves to **Assigned** when a volunteer is on it, and ends as **Resolved**. The status can only hold the allowed values (Open, Assigned, Completed, Resolved). Anything else is refused.

## Project structure

```
Final Project_SafeZone/
├── Models/
│   ├── User.cs               abstract parent of all users
│   ├── Citizen.cs
│   ├── Volunteer.cs
│   ├── Coordinator.cs
│   ├── HelpRequest.cs        abstract parent of all requests
│   ├── MedicalRequest.cs
│   ├── ShelterRequest.cs
│   └── FoodRequest.cs
├── Data/
│   └── Data.cs               shared storage: users, requests, sorting, login lookup
├── FrmLogin.cs               login screen
├── FrmCitizen.cs             citizen screen
├── FrmVolunteer.cs           volunteer screen
├── FrmCoordinator.cs         coordinator screen
├── FrmReport.cs              report screen
├── ClassDiagram1.cd          class diagram (Visual Studio)
└── Program.cs                starts the app
```

## Class diagram

```mermaid
classDiagram
  class User {
    <<abstract>>
    -username
    -password
    -fullName
    +RoleName()*
  }
  class HelpRequest {
    <<abstract>>
    -location
    -peopleCount
    -status
    +CalculatePriority()*
    +TypeName()*
  }
  User <|-- Citizen
  User <|-- Volunteer
  User <|-- Coordinator
  HelpRequest <|-- MedicalRequest
  HelpRequest <|-- ShelterRequest
  HelpRequest <|-- FoodRequest
  HelpRequest --> Citizen : Owner
  HelpRequest --> Volunteer : AssignedTo
```

`*` marks an abstract method. A request always has one owner (a citizen) and, once accepted, one assigned volunteer.

## OOP concepts used and where to find them

| Concept | Where |
|---|---|
| **Abstract classes** | `User`, `HelpRequest` |
| **Inheritance** | `Citizen`, `Volunteer`, `Coordinator` inherit from `User`. The three request types inherit from `HelpRequest`. |
| **Polymorphism** | Each request type overrides `CalculatePriority()`. The sorting code calls it without knowing the type. |
| **Encapsulation** | Private fields with public properties that validate values (`PeopleCount`, `Location`, `Status`, `Password`, and more). `Owner` has a private setter. |
| **Constructors** | Parameterized constructors in every class, `base(...)` chaining, and an overloaded `HelpRequest` constructor that uses `this(...)`. |
| **Exception handling** | Setters throw exceptions on invalid values. The forms catch them with `try-catch` and show a message. |
| **Arrays and sorting** | `Data.cs` keeps users and requests in arrays and sorts them by priority with a bubble sort. |

## Sustainable Development Goals

- **SDG 3: Good Health and Well-Being.** Medical requests get the highest priority.
- **SDG 11: Sustainable Cities and Communities.** Shelter and food coordination supports communities during disasters.
- **SDG 13: Climate Action.** Helps respond to climate-related disasters such as floods and wildfires.

## Limitations

- Data is kept in memory only, so everything resets when the app closes.
- Passwords are stored as plain text, which is fine for a course demo but not for a real system.
- Users cannot register themselves. Accounts are created in `Data.Init()`.

## Author

**Ibadullah Hasan**  
Information Systems Engineering, Muğla Sıtkı Koçman University
