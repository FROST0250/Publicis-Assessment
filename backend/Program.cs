using ABCPharmacy.Api.Interfaces;
using ABCPharmacy.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "ReactClient";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IMedicineService, MedicineService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors(CorsPolicy);
app.MapControllers();

app.Run();
