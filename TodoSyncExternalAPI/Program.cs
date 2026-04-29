using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;
using TodoSyncExternalAPI.Application.Interface;
using TodoSyncExternalAPI.Application.Services;
using TodoSyncExternalAPI.Infrastructure.DATA;
using TodoSyncExternalAPI.Infrastructure.Repositories;
using TodoSyncExternalAPI.Middleware;

namespace TodoSyncExternalAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ── Serilog setup ──────────────────────────────────────────────────────────
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/todosync-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7)
                .CreateLogger();

            var builder = WebApplication.CreateBuilder(args);
            // ── Database ───────────────────────────────────────────────────────────────
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null)));

            // ── HttpClient (named + typed) ─────────────────────────────────────────────
            builder.Services.AddHttpClient<IExternalTodoService, ExternalTodoService>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["ExternalApi:BaseUrl"]
                                             ?? "https://jsonplaceholder.typicode.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // ── Application Services ───────────────────────────────────────────────────
            builder.Services.AddScoped<ITodoRepository, TodoRepository>();
            builder.Services.AddScoped<TodoSyncService>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ── Middleware Pipeline ────────────────────────────────────────────────────
            app.UseGlobalExceptionMiddleware();  // Must be FIRST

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
