namespace ConsoleApp222;

public static class TicketExtensions
{
    public static string GetReceipt(this Ticket ticket)
    {
        return
$@"========== RECEIPT ==========
Movie    : {ticket.MovieName}
Price    : {ticket.Price}
Final    : {ticket.CalculateFinalPrice()}
Status   : {(ticket.IsBooked ? "Booked" : "Available")}
=============================";
    }

    public static decimal TotalRevenue(this Ticket[] tickets)
    {
        decimal total = 0;

        foreach (Ticket ticket in tickets)
        {
            if (ticket != null)
                total += ticket.CalculateFinalPrice();
        }

        return total;
    }
}