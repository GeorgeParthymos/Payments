using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//This is a service that I am going to use
builder.Services.AddDbContext<PaymentSystemDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));           //I am passing the ConnectionString from Configuration as an option to my service
});
builder.Services.AddCors();

var app = builder.Build();

//Adding middleware for CORS
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:3000", "https://localhost:3000"));

app.MapControllers();

using var scope = app.Services.CreateScope();                                               //We use service locator pattern to access our service 
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<PaymentSystemDbContext>();
    await context.Database.MigrateAsync();                                                  //Will create the DB if not exists
    await DbInitializer.SeedData(context);                                                  //Static method - no need to create new instance of the class
}

catch(Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occured during the migration");
}
app.Run();
