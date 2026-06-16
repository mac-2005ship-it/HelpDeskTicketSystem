using App.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces
{
    public interface ITicketService
    {
        void AddTicket(Ticket ticket);
        void UpdateTicket(Ticket ticket);
        void DeleteTicket(string id);
        List<Ticket> GetAllTickets();
        Ticket? GetTicketById(string id);
        Task<List<Ticket>> GetAllTicketsAsync();
    }
}
