using TicketManagement.Business;

TicketService ticketService = new();

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("===== Ticket Management System =====");
    Console.WriteLine("1. Create Ticket");
    Console.WriteLine("2. View All Tickets");
    Console.WriteLine("3. Search Ticket");
    Console.WriteLine("4. Exit");
    Console.Write("Select Option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Ticket Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Title: ");
            string title = Console.ReadLine() ?? string.Empty;

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? string.Empty;

            ticketService.CreateTicket(id, title, description);

            Console.WriteLine("Ticket created successfully.");
            break;

        case "2":
            var tickets = ticketService.GetAllTickets();

            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets found.");
            }
            else
            {
                foreach (var ticket in tickets)
                {
                    Console.WriteLine(
                        $"{ticket.Id} | {ticket.Title} | {ticket.Description} | {ticket.Status}");
                }
            }

            break;

        case "3":
            Console.Write("Enter Ticket Id: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            var searchedTicket = ticketService.GetTicketById(searchId);

            if (searchedTicket == null)
            {
                Console.WriteLine("Ticket not found.");
            }
            else
            {
                Console.WriteLine($"Id: {searchedTicket.Id}");
                Console.WriteLine($"Title: {searchedTicket.Title}");
                Console.WriteLine($"Description: {searchedTicket.Description}");
                Console.WriteLine($"Status: {searchedTicket.Status}");
            }

            break;

        case "4":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}