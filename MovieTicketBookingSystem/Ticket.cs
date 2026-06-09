namespace MovieTicketBookingSystem;

public class Ticket
{
    public string MoviesName { get; }
    decimal _price;
    private static int _totalTickets;
    public int TicketId { get; }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value > 0) _price = value;
        }
    }

    public decimal PriceAfterTax => Price * 1.14m;

    public Ticket(string moviesName, decimal price)
    {
        MoviesName = moviesName;
        Price = price;
        TicketId = ++_totalTickets;
    }

    public static int GetTotalTickets() => _totalTickets;

    override public string ToString() =>
        $"Ticket #{TicketId} | {this.MoviesName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
}