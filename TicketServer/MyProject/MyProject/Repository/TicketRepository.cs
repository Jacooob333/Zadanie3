using MyProject.Models;
using StackExchange.Redis;
using System.Text.Json;

namespace MyProject.Repository
{
    public class TicketRepository : ITicketRepository
    {
        readonly IDatabase redis;

        public TicketRepository(IConnectionMultiplexer redis)
        {
            this.redis = redis.GetDatabase();
        }

        public async Task InitializeTicketsAsync(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var ticket = new Ticket
                {
                    Id = i+1,
                    Status="Available"
                };
                await redis.StringSetAsync($"ticket:{i+1}",JsonSerializer.Serialize(ticket));
            }
        }

        public async Task<List<Ticket>> GetTicketsAsync(int count)
        {
            var tickets = new List<Ticket>();

            for(int i = 0; i < count; i++)
            {
                var result = await redis.StringGetAsync($"ticket:{i + 1}");
                if (result.HasValue)
                {
                    tickets.Add(JsonSerializer.Deserialize<Ticket>(result!)!);
                }
            }
            return tickets;
        }

        public async Task<Ticket?> GetTicketAsync(int id)
        {
            var ticket = await redis.StringGetAsync($"ticket:{id}");

            if (!ticket.HasValue)
            {
                return null;
            }
            return JsonSerializer.Deserialize<Ticket>(ticket!);
        }

        public async Task UpdateTicketsStatusAsync(int id, string status)
        {
            var ticket = await GetTicketAsync(id);

            if(ticket != null)
            {
                ticket.Status = status;
                await redis.StringSetAsync($"ticket:{id}", JsonSerializer.Serialize(ticket));
            }
        }

        public async Task ClearDatabase()
        {
            var server = redis.Multiplexer.GetServer(redis.Multiplexer.GetEndPoints()[0]);

            await foreach(var key in server.KeysAsync(pattern: "ticket:*"))
            {
                await redis.KeyDeleteAsync(key);
            }
        }

        

    }
}
