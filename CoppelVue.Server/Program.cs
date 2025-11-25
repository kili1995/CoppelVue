using CoppelVue.Application;
using CoppelVue.Data.Context;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "VueClient",
        policy =>
        {
            policy.WithOrigins("https://localhost", "https://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

string tempPath = Path.GetTempPath();
string fileName = "coppeldatabase.tmp";
string fullPath = Path.Combine(tempPath, fileName);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite($"Data Source={fullPath}");
});

builder.Services.AddApplication();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();

    if (!dbContext.TaskStatuses.Any())
    {
        dbContext.TaskStatuses.AddRange(
            new CoppelVue.Data.Models.TaskStatus()
            {
                Description = "Pendiente",
                Id = 1
            },
            new CoppelVue.Data.Models.TaskStatus()
            {
                Description = "Asignada",
                Id = 2
            },
            new CoppelVue.Data.Models.TaskStatus()
            {
                Description = "Realizada",
                Id = 3
            },
            new CoppelVue.Data.Models.TaskStatus()
            {
                Description = "Cancelada",
                Id = 4
            });
        dbContext.SaveChanges();
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("VueClient");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");


app.Run();
