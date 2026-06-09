namespace MovieTicketBookingSystem;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; }
    public decimal ServiceFee { get; }= 50;

    public VIPTicket(bool loungeAccess, decimal serviceFee, string moviesName, decimal price) : base(moviesName, price)
    {
        LoungeAccess = loungeAccess;
        ServiceFee = serviceFee;
    }

    public override string ToString() =>
        $"{base.ToString()} | Lounge Access: {LoungeAccess} | Service Fee: {ServiceFee} EGP";
}