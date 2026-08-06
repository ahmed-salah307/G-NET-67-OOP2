using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        // 3a. Indexer by integer index
        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        // 3b. Indexer / Search Method by movie name
        public Ticket this[string movieName]
        {
            get
            {
                foreach (var ticket in tickets)
                {
                    if (ticket != null && ticket.MovieName.Equals(movieName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return ticket;
                    }
                }
                return null;
            }
        }

        // 3c. Method to add a ticket to the first available slot
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }
}