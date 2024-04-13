using TicketReservationManager.Models;
using TicketReservationManager.Services;

var builder = WebApplication.CreateBuilder(args);

var logger = LoggerFactory.Create(config =>
{
    config.AddConsole();
}).CreateLogger("TicketReservation");

builder.Services.Configure<DBConnection>(
    builder.Configuration.GetSection("MongoDB"));
builder.Services.AddSingleton<AdminManagerService>();
builder.Services.AddSingleton<TravelarManagerService>();
builder.Services.AddSingleton<TrainService>();
builder.Services.AddSingleton<TrainScheduleService>();
builder.Services.AddSingleton<ReservationService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost", 
                            "http://localhost:3000", 
                            "http://localhost:5246")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});

var app = builder.Build();
app.Logger.LogInformation("Ticket Reservation Manager Started");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
