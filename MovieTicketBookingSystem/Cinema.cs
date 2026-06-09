namespace MovieTicketBookingSystem;

class Projector
{
    public bool IsRunning { get; private set; }

    public void Start()
    {
        IsRunning = true;
        Console.WriteLine("Projector is running");
    }

    public void Stop()
    {
        IsRunning = false;
        Console.WriteLine("Projector stopped");
    }
}

internal class Cinema
{
    public string CinemaName { get; }
    private Projector _projector = new Projector();
    private Ticket[] _tickets = new Ticket[20];

    public Cinema(string cinemaName)
    {
        CinemaName = cinemaName;
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] == null)
            {
                _tickets[i] = t;
                return;
            }
        }

        Console.WriteLine("Cinema is complete");
    }

    public void PrintAllTickets()
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] != null) Console.WriteLine(_tickets[i].ToString());
        }
    }

    public void OpenCinema()
    {
        _projector.Start();
    }

    public void CloseCinema()
    {
        _projector.Stop();
    }
}