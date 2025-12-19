
using MyProject.Repository;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;

namespace MyProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            //redis
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect("localhost:6379, abortConnect=false")
            );

            //redlock
            builder.Services.AddSingleton<IDistributedLockFactory>(sp =>
            {
                var multiplexers = new List<RedLockMultiplexer> {
                    new RedLockMultiplexer(sp.GetRequiredService<IConnectionMultiplexer>())
                };

                return RedLockFactory.Create(multiplexers);
            });

            builder.Services.AddSingleton<ITicketRepository, TicketRepository>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
