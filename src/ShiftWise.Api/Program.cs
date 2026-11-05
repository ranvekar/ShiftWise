var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSingleton<ShiftWise.Api.Services.EmployeeStore>();
builder.Services.AddSingleton<ShiftWise.Api.Services.ShiftStore>();
builder.Services.AddSingleton<ShiftWise.Api.Services.AssignmentStore>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
