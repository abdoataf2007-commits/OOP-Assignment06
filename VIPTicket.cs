
namespace ConsoleApp222;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; set; } = 100;
    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price)
    {
        LoungeAccess = loungeAccess;
    }
    public override void Print()
    {
        Console.WriteLine(
      $"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new VIPTicket(MovieName, Price, LoungeAccess);
    }

    public override decimal CalculateFinalPrice()
    {
        return (Price + ServiceFee) * 1.14m;

    }
}