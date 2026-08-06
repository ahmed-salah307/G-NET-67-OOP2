using System;
using System.Collections.Generic;
using System.Text;



namespace MovieTicketBooking
{
    public class Ticket
    {
        // Static Fields and Properties
        private static int ticketCounter = 0;
        public int TicketId { get; private set; }

        // Backing Fields for Encapsulation
        private string movieName;
        private double price;

        // Encapsulated Properties with Validation
        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    movieName = value;
                }
            }
        }

        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                {
                    price = value;
                }
            }
        }

        // Calculated Property (Read-only)
        public double PriceAfterTax => Price * 1.14;

        // Constructors
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public Ticket(string movieName)
            : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50.0)
        {
        }

        // Static Method
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }
}