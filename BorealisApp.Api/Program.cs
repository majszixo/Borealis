using BorealisApp.Api.Services;

var builder = WebApplication.CreateBuilder(args); //Creation of the web application builder

builder.Services.AddControllers();
builder.Services.AddSingleton<EventService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();
app.MapControllers();
app.Run();