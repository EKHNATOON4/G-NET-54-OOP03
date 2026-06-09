namespace MovieTicketBookingSystem;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; }

    public IMAXTicket(bool is3D, string moviesName, decimal price) : base(moviesName, is3D ? price + 30m : price)
    {
        Is3D = is3D;
    }

    public override string ToString() => $"{base.ToString()} | Is3D: {Is3D}";
}