using MiniSimulator.Infrastructure;
using MiniSimulator.Application;

namespace MiniSimulator.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("SimulatorConnection") ??
                throw new InvalidOperationException("Connection string 'SimulatorConnection' was not found.");

            builder.Services.AddInfrastructureServices(connectionString);
            builder.Services.AddApplicationServices();


            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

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
