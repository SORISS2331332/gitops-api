using api_test.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<DataContext>();
    if (context.Database.GetPendingMigrations().Any())
    {
        context.Database.Migrate();
    }
    if (!context.GitOpsUsers.Any())
    {
        context.GitOpsUsers.AddRange(
            new api_test.GitOpsUser { FirstName = "John", LastName = "Doe", Age = 30 },
            new api_test.GitOpsUser { FirstName = "Jane", LastName = "Doe", Age = 25 },
            new api_test.GitOpsUser { FirstName = "Peter", LastName = "Jones", Age = 42 }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
