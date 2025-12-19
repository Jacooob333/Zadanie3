using MyProject.Models;

namespace MyProject.Repository
{
    public interface ITicketRepository
    {
        Task<List<Ticket>> GetTicketsAsync(int count);
        Task<Ticket?> GetTicketAsync(int id);
        Task InitializeTicketsAsync(int count);

        Task UpdateTicketsStatusAsync(int id, string status);
        Task ClearDatabase();
    }
}
