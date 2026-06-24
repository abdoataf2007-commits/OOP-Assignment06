namespace ConsoleApp222;

internal class Program
{
    static void Main(string[] args)
    { 
   Cinema cinema = new Cinema("Galaxy Cinema");

    cinema.OpenCinema();

        StandardTicket t1 = new StandardTicket("Avengers", 100, "A1");
    VIPTicket t2 = new VIPTicket("Batman", 200, true);
    IMAXTicket t3 = new IMAXTicket("Avatar", 300, true);

    t1.SetPrice(150);
        t1.SetPrice(100, 1.5m);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Cinema.ProcessTicket(t2);

        cinema.CloseCinema();

        Console.WriteLine("Total Tickets: " + Ticket.GetTotalTickets());
        t1.Book();
        t2.Book();
        t3.Book();
        VIPTicket clone = (VIPTicket)t2.Clone();
        clone.MovieName = "Interstellar";

        Console.WriteLine("Original:");
        t2.Print();

        Console.WriteLine("Clone:");
        clone.Print();
        t1.Cancel();
        t1.Print();
        // Ticket t = new Ticket("Test",100);
        // ERROR: Cannot create instance of abstract type 'Ticket'

        Ticket[] allTickets =
        {
    t1,
    t2,
    t3
};
        Console.WriteLine("\n--- Polymorphism ---");

        foreach (Ticket ticket in allTickets)
        {
            Console.WriteLine(
                $"{ticket.GetType().Name} => Final Price: {ticket.CalculateFinalPrice():F2}");
        }
        Console.WriteLine("\n--- Receipt ---");
        Console.WriteLine(t2.GetReceipt());
        Console.WriteLine("\n--- Total Revenue ---");
        Console.WriteLine($"Total Revenue: {allTickets.TotalRevenue():F2}");
    }
}

