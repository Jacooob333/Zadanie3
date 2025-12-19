using TicketClient.Models;

namespace TicketClient.Services
{
    public class TicketService
    {

        readonly HttpClient httpClient;

        public TicketService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<Ticket>> GetTicketsAsync(int count = 10)
        {
            return await httpClient.GetFromJsonAsync<List<Ticket>>($"Tickets?count={count}")
                ?? new List<Ticket>();
        }
        public async Task InitializeTicketsAsync(int count) 
        {
            await httpClient.PostAsync($"Tickets/init/{count}",null);
        }

        public async Task<string> BuyTicketAsync(int id)
        {
            var response = await httpClient.PostAsync($"Tickets/buy/{id}", null);

            return await response.Content.ReadAsStringAsync();
        }
    }
}
