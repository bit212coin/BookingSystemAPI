using BookingBusinessLayer;
using BookingDataAccessLayer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<UsersDataAccess>();
builder.Services.AddScoped<UsersBusiness>();

builder.Services.AddScoped<RoomsDataAccess>();
builder.Services.AddScoped<RoomsBusiness>();

builder.Services.AddScoped<AmenitiesDataAccess>();
builder.Services.AddScoped<AmenitiesBusiness>();

builder.Services.AddScoped<CitiesDataAccess>();
builder.Services.AddScoped<CitiesBusiness>();

builder.Services.AddScoped<BookingsDataAccess>();
builder.Services.AddScoped<BookingsBusiness>();

builder.Services.AddScoped<HotelAmenitiesDataAccess>();
builder.Services.AddScoped<HotelAmenitiesBusiness>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();