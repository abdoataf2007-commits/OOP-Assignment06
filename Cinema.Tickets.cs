namespace ConsoleApp222;

public partial class Cinema
{
    public string CinemaName { get; set; }
    public Projector Projector { get; set; }

    private Ticket[] tickets = new Ticket[20];

    public Cinema(string cinemaName)
    {
        CinemaName = cinemaName;
        Projector = new Projector();
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return;
            }
        }
    }

    public static void ProcessTicket(Ticket t)
    {
        t.Print();
    }
}