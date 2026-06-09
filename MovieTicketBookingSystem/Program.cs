﻿namespace MovieTicketBookingSystem;

class Program
{
    static void Main(string[] args)
    {
        Cinema cinema = new Cinema("EKHNATOON");
        Console.WriteLine("========== Cinema Opened ==========");
        cinema.OpenCinema();
        
        cinema.AddTicket(new StandardTicket("A-5","Inception", 120));
        cinema.AddTicket(new VIPTicket(true, 50, "Avengers", 200));
        cinema.AddTicket(new IMAXTicket(false, "Dune", 180));

        Console.WriteLine("\n========== All Tickets ==========");
        cinema.PrintAllTickets();

        Console.WriteLine("\n========== Statistics ==========");
        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

        Console.WriteLine($"\nBooking Ref 1: {BookingHelper.GenerateBookingReference()}" +
                          $"\nBooking Ref 2: {BookingHelper.GenerateBookingReference()}\n");

        Console.WriteLine($"Group Discount (5 x 100 EGP): {BookingHelper.CalcGroupDiscount(5, 100)} (10% off)");

        Console.WriteLine("\n========== Cinema Closed ==========");
        cinema.CloseCinema();
    }
}