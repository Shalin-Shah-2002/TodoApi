using Microsoft.EntityFrameworkCore;
using TodoApiPg.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) Add DbContext with PostgreSQL provider
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");

builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2) Add controllers
builder.Services.AddControllers();

// 3) Add Swagger for API docs (only for development normally)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4) Automatically apply pending migrations at startup (optional but handy in dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    db.Database.Migrate();
}

// 5) Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();