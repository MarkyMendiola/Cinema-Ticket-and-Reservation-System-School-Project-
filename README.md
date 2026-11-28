# Cinema Ticket and Reservation System

A C# console application for booking cinema tickets. It was made for an Object-Oriented Programming (OOP) class and demonstrates classes, inheritance, abstraction and polymorphism.

## Members

- Custodio, Gabriel C.
- Fernandez, Florence I.
- Manual, Joko Mcklien E.
- Mendiola, Marky Charles P.
- Olayvar, Daren Steven B.
- Sarmiento, Brixz N.
  
## Features

- List movies with their screenings, schedules and prices
- View available seats for a screening
- Create a reservation with a seat and ticket type
- View a reservation using its confirmation code
- Cancel a reservation and free the seat

## Requirements

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) or newer (if you use a newer version, change `TargetFramework` in `CinemaReservation.csproj`)

## How to run

Open a terminal in the project folder and run:

```
dotnet build
dotnet run
```

In Visual Studio, open `CinemaReservation.csproj` and press F5.

## Menu

| Option | Action |
|---|---|
| 1 | List of Movies |
| 2 | View Available Seats |
| 3 | Create Reservation |
| 4 | View Reservation |
| 5 | Cancel Reservation |
| 0 | Exit |

## Ticket types

The ticket price is the screening's base price multiplied by the ticket type's rate.

| Ticket | Rate |
|---|---|
| Regular | x 1.00 |
| Student | x 0.50 |
| Senior | x 0.40 |
| PWD | x 0.35 |
| VIP | x 1.30 |

## Seats

Each screening has 20 seats: rows A to D, seats 1 to 5 (for example `A1` or `D5`).

## Confirmation codes

Each reservation gets a unique code made of `CIN` and a number from 1000 to 9999 (for example `CIN4821`). Codes are case-sensitive.

## Classes

| Class | Purpose |
|---|---|
| `Movie` | Stores movie details |
| `Screening` | Stores a showing of a movie and manages its seats |
| `Customer` | Stores the customer's name |
| `Ticket` (abstract) | Base class for ticket types |
| `RegularTicket`, `StudentTicket`, `SeniorTicket`, `PwdTicket`, `VipTicket` | Each calculates its own price |
| `Reservation` | Links a customer, screening, seat and ticket |
| `ReservationManager` | Handles movies, screenings and reservations |
| `Program` | Runs the menu |

## Notes

Reservations are stored in memory only, so all data is cleared when the program exits.
