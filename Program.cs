using KegTrackingAPI.Helpers.Interfaces;
using KegTrackingAPI.Helpers;
using KegTrackingAPI.Repositories.Interfaces;
using KegTrackingAPI.Repositories;
using KegTrackingAPI.Services.Interfaces;
using KegTrackingAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDbHelper, DbHelper>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IKegRegistration, KegRegistrationRepository>();
builder.Services.AddScoped<IKegRegistrationService, KegRegistrationServicecs>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IFiilingRepository, FiilingRepository>();
builder.Services.AddScoped<IFiilingService, FiilingService>();

   




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
