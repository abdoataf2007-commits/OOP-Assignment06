namespace ConsoleApp222;

public partial class Cinema
{
    public void OpenCinema()
    {
        Console.WriteLine("=== Cinema Opened ===");
        Projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("=== Cinema Closed ===");
        Projector.Stop();
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");

        foreach (Ticket ticket in tickets)
        {
            if (ticket != null)
            {
                ticket.Print();
            }
        }
    }
}