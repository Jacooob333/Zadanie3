using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using MyProject.Repository;
using RedLockNet;

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        readonly ITicketRepository repo;
        readonly IDistributedLockFactory redlock;

        public TicketsController(ITicketRepository repo, IDistributedLockFactory redlock)
        {
            this.repo = repo;
            this.redlock = redlock;
        }

        [HttpGet]
        public async Task<List<Ticket>> GetTickets([FromQuery] int count = 10)
        {
            return await repo.GetTicketsAsync(count);   
        }

        [HttpPost("init/{count:int}")]
        public async Task<IActionResult> InitializeTickets(int count)
        {
            await repo.ClearDatabase();
            await repo.InitializeTicketsAsync(count);

            return Ok("Tickets initialized");
        }

        [HttpPost("buy/{id:int}")]
        public async Task<IActionResult> BuyTicket(int id)
        {
            var resource = $"ticket:{id}";
            var expiry = TimeSpan.FromSeconds(10);

            using var lease = await redlock.CreateLockAsync(resource, expiry);

            if (lease.IsAcquired)
            {
                var ticket = await repo.GetTicketAsync(id);
                if(ticket== null)
                {
                    return NotFound("Ticket doesn't exist");

                }
                if(ticket.Status != "Available")
                {
                    return Conflict("Ticket is sold");
                }

                await Task.Delay(1000);// symulacja opóznienia
                await repo.UpdateTicketsStatusAsync(id, "Sold");

                return Ok("Purchase successful");
            }
            else
            {
                return Conflict("Error with block tickets");
            }
        }
    }
}
