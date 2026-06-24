

namespace ConsoleApp222;

public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    public string MovieName { get; set; }
    public decimal Price { get; set; } = 0;
    public int TicketId { get; }
    public bool IsBooked { get; set; }

    private static int counter = 0;

    public Ticket(string movieName, decimal price)
    {
        if (price <= 0)
            throw new Exception("Price must be greater than 0");

        MovieName = movieName;
        Price = price;

        TicketId = ++counter;
        IsBooked = false;
    }



    public decimal PriceAfterTax
    {
        get
        {
            return Price + (Price * 0.14m);
        }
    }
    public abstract decimal CalculateFinalPrice();
    public abstract void Print();

    public abstract object Clone();

    public void SetPrice(decimal price)
    {
        Price = price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }

    public static int GetTotalTickets()
    {
        return counter;
    }

    public bool Book()
    {
        if (IsBooked)
            return false;

        IsBooked = true;
        return true;
    }

    public bool Cancel()
    {
        if (!IsBooked)
            return false;

        IsBooked = false;
        return true;
    }
}