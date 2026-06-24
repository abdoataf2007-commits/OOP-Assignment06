

namespace ConsoleApp222;


    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, price + (is3D ? 30 : 0))
        {
            Is3D = is3D;
        }

    public override void Print()
    {
        Console.WriteLine(
            $"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} Final: {CalculateFinalPrice()}, | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new IMAXTicket(MovieName, Price, Is3D);
    }

    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;
    }
}



