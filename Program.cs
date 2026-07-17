using Microsoft.EntityFrameworkCore;
using PlantTracker;
using PlantTracker.BackgroundServices;
using PlantTracker.Middleware;
using PlantTracker.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ProjectContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 26)))
);

builder.Services.AddScoped(typeof(IService<>), typeof(Service<>));

builder.Services.AddHostedService<DailyResetService>(); // Daily Reset of Earned Today

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Add to track endpoints
builder.Services.AddSwaggerGen();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProjectContext>();
    context.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // <-- Generates the raw JSON
    app.UseSwaggerUI(); // <-- Generates the webpage UI. Go to {root}/swagger to view.
}

app.UseMiddleware<DatabaseExceptionMiddleware>();
app.MapControllers();

app.Run();
