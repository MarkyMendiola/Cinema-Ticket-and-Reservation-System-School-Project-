using System;
using System.Collections.Generic;

// MOVIE CLASS
class Movie
{
    public int MovieID;
    public string Title;
    public string Genre;
    public int Duration;

    public Movie(int id, string title, string genre, int duration)
    {
        MovieID = id;
        Title = title;
        Genre = genre;
        Duration = duration;
    }
}


// SCREENING CLASS
class Screening
{
    public int ScreeningID;
    public Movie Movie;
    public string Schedule;
    public int ScreenNumber;
    public double BasePrice;

    private List<string> Seats;
    private List<string> ReservedSeats;

    public Screening(int id, Movie movie, string schedule,
        int screen, double price)
    {
        ScreeningID = id;
        Movie = movie;
        Schedule = schedule;
        ScreenNumber = screen;
        BasePrice = price;

        Seats = new List<string>();
        ReservedSeats = new List<string>();

        string[] rows = { "A", "B", "C", "D" };

        for (int i = 0; i < rows.Length; i++)
        {
            for (int j = 1; j <= 5; j++)
            {
                Seats.Add(rows[i] + j);
            }
        }
    }

    public bool IsAvailable(string seat)
    {
        return Seats.Contains(seat) &&
               !ReservedSeats.Contains(seat);
    }

    public bool ReserveSeat(string seat)
    {
        if (!IsAvailable(seat))
            return false;

        ReservedSeats.Add(seat);
        return true;
    }

    public void ReleaseSeat(string seat)
    {
        ReservedSeats.Remove(seat);
    }

    public void DisplaySeats()
    {
        Console.WriteLine("\nAvailable Seats:");

        foreach (string seat in Seats)
        {
            if (ReservedSeats.Contains(seat))
                Console.Write("[XX] ");
            else
                Console.Write("[" + seat + "] ");

            if (seat.EndsWith("5"))
                Console.WriteLine();
        }
    }
}

// CUSTOMER CLASS
class Customer
{
    public string Name;

    public Customer(string name)
    {
        Name = name;
    }
}

// ABSTRACT TICKET CLASS
abstract class Ticket
{
    public abstract string TicketType { get; }

    public abstract double CalculatePrice(double basePrice);
}

// INHERITANCE
// REGULAR TICKET
class RegularTicket : Ticket
{
    public override string TicketType
    {
        get { return "Regular"; }
    }

    public override double CalculatePrice(double basePrice)
    {
        return basePrice;
    }
}

// STUDENT TICKET
class StudentTicket : Ticket
{
    public override string TicketType
    {
        get { return "Student"; }
    }

    public override double CalculatePrice(double basePrice)
    {
        return basePrice * 0.50;
    }
}

// SENIOR TICKET
class SeniorTicket : Ticket
{
    public override string TicketType
    {
        get { return "Senior"; }
    }

    public override double CalculatePrice(double basePrice)
    {
        return basePrice * 0.40;
    }
}

// PWD TICKET
class PwdTicket : Ticket
{
    public override string TicketType
    {
        get { return "PWD"; }
    }

    public override double CalculatePrice(double basePrice)
    {
        return basePrice * 0.35;
    }
}

// VIP TICKET
class VipTicket : Ticket
{
public override string TicketType
    {
        get { return "VIP"; }
    }

    public override double CalculatePrice(double basePrice)
    {
        return basePrice * 1.30;     // change from 0.90 to 1.30
    }
}

// RESERVATION CLASS
class Reservation
{
    public string ConfirmationCode;
    public Customer Customer;
    public Screening Screening;
    public string Seat;
    public Ticket Ticket;
    public double TotalPrice;
    public bool IsActive;

    public Reservation(string code, Customer customer,
        Screening screening, string seat, Ticket ticket)
    {
        ConfirmationCode = code;
        Customer = customer;
        Screening = screening;
        Seat = seat;
        Ticket = ticket;

        TotalPrice = ticket.CalculatePrice(screening.BasePrice);
        IsActive = true;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\n--- RESERVATION DETAILS ---");
        Console.WriteLine("Confirmation: " + ConfirmationCode);
        Console.WriteLine("Customer: " + Customer.Name);
        Console.WriteLine("Movie: " + Screening.Movie.Title);
        Console.WriteLine("Schedule: " + Screening.Schedule);
        Console.WriteLine("Screen: " + Screening.ScreenNumber);
        Console.WriteLine("Seat: " + Seat);
        Console.WriteLine("Ticket: " + Ticket.TicketType);
        Console.WriteLine("Price: PHP " + TotalPrice.ToString("0.00"));
        Console.WriteLine("Status: " + (IsActive ? "Active" : "Cancelled"));
    }
}

// RESERVATION MANAGER
class ReservationManager
{
    private List<Movie> Movies;
    private List<Screening> Screenings;
    private List<Reservation> Reservations;
    private Random Randomizer;

    public ReservationManager()
    {
        Movies = new List<Movie>();
        Screenings = new List<Screening>();
        Reservations = new List<Reservation>();
        Randomizer = new Random();

        SampleData();
    }

    //Movies Availables
    private void SampleData()
    {
        int movieId = 1000;
        int screenId = 100;
        int roomNum = 1;

        // mga movies
        Movie m1 = new Movie(movieId++, "9", "Animation, Post-apocalyptic,  Science Fiction", 118);
        Movie m2 = new Movie(movieId++, "I Am a Hero", "Horror, Action ", 126);
        Movie m3 = new Movie(movieId++, "Parasite", "Drama,  Psychological Thriller", 132);
        Movie m4 = new Movie(movieId++, "The Truman Show ", "Science Fiction, Psychological Drama", 103);
        Movie m5 = new Movie(movieId++, "War of the Worlds", "Action, Horror", 116);

        Movies.Add(m1);
        Movies.Add(m2);
        Movies.Add(m3);
        Movies.Add(m4);
        Movies.Add(m5);

        // Yung date and time and number of screening
        // ID, M1 = MOVIE, "" = DATE AND TIME, 1,2,3,ETC = ROOM NUM, 250, 180, ETC = PRICES
        Screenings.Add(new Screening(screenId++, m1,
            "November 25, 2026 - 10:00 AM", roomNum++, 250));

        Screenings.Add(new Screening(screenId++, m1,
            "November 25, 2026 - 2:00 PM", roomNum++, 250));

        Screenings.Add(new Screening(screenId++, m2,
            "November 25, 2026 - 11:00 AM", roomNum++, 220));

        Screenings.Add(new Screening(screenId++, m2,
            "November 25, 2026 - 4:00 PM", roomNum++, 220));

        Screenings.Add(new Screening(screenId++, m3,
            "November 25, 2026 - 1:00 PM", roomNum++, 180));

        Screenings.Add(new Screening(screenId++, m3,
            "November 25, 2026 - 6:00 PM", roomNum++, 180));

        // new day 
        roomNum = 1;
        Screenings.Add(new Screening(screenId++, m4,
            "November 26, 2026 - 10:00 AM", roomNum++, 180));

        Screenings.Add(new Screening(screenId++, m4,
            "November 26, 2026 - 3:00 PM", roomNum++, 180));

        Screenings.Add(new Screening(screenId++, m5,
            "November 26, 2026 - 6:00 PM", roomNum++, 150));

        Screenings.Add(new Screening(screenId++, m5,
            "November 26, 2026 - 9:00 PM", roomNum++, 150));

    }

    public void DisplayMovies()
    {
        Console.WriteLine("\n--- MOVIES ---");

        foreach (Movie movie in Movies)
        {
            Console.WriteLine("\nMovie ID: " + movie.MovieID);
            Console.WriteLine("Title: " + movie.Title);
            Console.WriteLine("Genre: " + movie.Genre);
            Console.WriteLine("Duration: " + movie.Duration + " minutes");

            foreach (Screening screening in Screenings)
            {
                if (screening.Movie == movie)
                {
                    Console.WriteLine("Screening ID: " +
                        screening.ScreeningID);
                    Console.WriteLine("Schedule: " + screening.Schedule);
                    Console.WriteLine("Price: PHP " + screening.BasePrice);
                }
            }
        }
    }

    public Screening FindScreening(int id)
    {
        foreach (Screening screening in Screenings)
        {
            if (screening.ScreeningID == id)
                return screening;
        }

        return null;
    }

    public void ViewSeats()
    {
        Console.Write("Enter Screening ID: ");

        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Screening screening = FindScreening(id);

        if (screening == null)
        {
            Console.WriteLine("Screening not found.");
            return;
        }

        screening.DisplaySeats();
    }

    public void CreateReservation()
    {
        Console.Write("\nCustomer Name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Screening ID: ");

        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid screening ID.");
            return;
        }

        Screening screening = FindScreening(id);

        if (screening == null)
        {
            Console.WriteLine("Screening not found.");
            return;
        }

        screening.DisplaySeats();

        Console.Write("\nChoose Seat: ");
        string seat = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(seat))
        {
            Console.WriteLine("Seat cannot be empty.");
            return;
        }

        seat = seat.ToUpper();

        if (!screening.IsAvailable(seat))
        {
            Console.WriteLine("Seat is unavailable or invalid.");
            return;
        }

        Console.WriteLine("\nTicket Types:");
        Console.WriteLine("1. Regular");
        Console.WriteLine("2. Student");
        Console.WriteLine("3. Senior");
        Console.WriteLine("4. PWD");
        Console.WriteLine("5. VIP");

        Console.Write("Choose Ticket: ");

        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Invalid ticket type.");
            return;
        }

        Ticket ticket = null;

        switch (choice)
        {
            case 1:
                ticket = new RegularTicket();
                break;

            case 2:
                ticket = new StudentTicket();
                break;

            case 3:
                ticket = new SeniorTicket();
                break;
            case 4:
                ticket = new PwdTicket();
                break;
            case 5:
                ticket = new VipTicket();
                break;

            default:
                Console.WriteLine("Invalid ticket type.");
                return;
        }

        if (!screening.ReserveSeat(seat))
        {
            Console.WriteLine("Seat is no longer available.");
            return;
        }

        string code;

        do
        {
            code = "CIN" + Randomizer.Next(1000, 10000); // generator para sa reserv. conf. code
        }
        while (FindReservation(code) != null);

        Customer customer = new Customer(name);

        Reservation reservation = new Reservation(
            code, customer, screening, seat, ticket);

        Reservations.Add(reservation);

        Console.WriteLine("\nReservation successful!");
        reservation.DisplayDetails();
    }

    public Reservation FindReservation(string code)
    {
        foreach (Reservation reservation in Reservations)
        {
            if (reservation.ConfirmationCode == code)
                return reservation;
        }

        return null;
    }

    public void ViewReservation()
    {
        Console.Write("\nConfirmation Code: ");
        string code = Console.ReadLine();

        Reservation reservation = FindReservation(code);

        if (reservation == null)
        {
            Console.WriteLine("Reservation not found.");
            return;
        }

        reservation.DisplayDetails();
    }

    public void CancelReservation()
    {
        Console.Write("\nConfirmation Code: ");
        string code = Console.ReadLine();

        Reservation reservation = FindReservation(code);

        if (reservation == null)
        {
            Console.WriteLine("Reservation not found.");
            return;
        }

        if (!reservation.IsActive)
        {
            Console.WriteLine("Reservation already cancelled.");
            return;
        }

        reservation.Screening.ReleaseSeat(reservation.Seat);
        reservation.IsActive = false;

        Console.WriteLine("Reservation cancelled successfully.");
        Console.WriteLine("Seat " + reservation.Seat + " is now available.");
    }
}

// MAIN PROGRAM
class Program
{
    static void Main(string[] args)
    {
        ReservationManager manager = new ReservationManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine(" CINEMA RESERVATION SYSTEM");
            Console.WriteLine("==============================");
            Console.WriteLine("1. List of Movies");
            Console.WriteLine("2. View Available Seats");
            Console.WriteLine("3. Create Reservation");
            Console.WriteLine("4. View Reservation");
            Console.WriteLine("5. Cancel Reservation");
            Console.WriteLine("0. Exit");
            Console.WriteLine("==============================");

            Console.Write("Choose Option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    manager.DisplayMovies();
                    break;

                case "2":
                    manager.ViewSeats();
                    break;

                case "3":
                    manager.CreateReservation();
                    break;

                case "4":
                    manager.ViewReservation();
                    break;

                case "5":
                    manager.CancelReservation();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Thank you for using the system!");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice.");
                    break;
            }
        }
    }
}

