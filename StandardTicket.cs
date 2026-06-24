

namespace ConsoleApp222;

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        SeatNumber = seatNumber;
    }

    public override void Print()
    {
        Console.WriteLine(
      $"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new StandardTicket(MovieName, Price, SeatNumber);
    }

    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;

    }
}
