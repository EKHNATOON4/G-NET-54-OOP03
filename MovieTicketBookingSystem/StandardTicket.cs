namespace MovieTicketBookingSystem;

class StandardTicket : Ticket
{
    public string SeatNumber { get; }
    public StandardTicket(string seatNumber, string moviesName, decimal price) : base(moviesName, price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString() => $"{base.ToString()} | SeatNumber: {SeatNumber}";
}