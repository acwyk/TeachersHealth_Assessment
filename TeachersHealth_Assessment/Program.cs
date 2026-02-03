using TeachersHealth_Assessment.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register IDbConnector for MediatR handlers
builder.Services.AddScoped<IDbConnector, DbConnector>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
// Register app services required by MediatR handlers


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

// app.UseAuthorization();
app.MapControllers();


app.UseHttpsRedirection();
app.Run();