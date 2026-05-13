using BookingBusinessLayer;
using BookingDataAccessLayer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// ================= USERS =================
builder.Services.AddScoped<UsersDataAccess>();
builder.Services.AddScoped<UsersBusiness>();

// ================= ROOMS =================
builder.Services.AddScoped<RoomsDataAccess>();
builder.Services.AddScoped<RoomsBusiness>();

// ================= AMENITIES =================
builder.Services.AddScoped<AmenitiesDataAccess>();
builder.Services.AddScoped<AmenitiesBusiness>();

// ================= CITIES =================
builder.Services.AddScoped<CitiesDataAccess>();
builder.Services.AddScoped<CitiesBusiness>();

// ================= BOOKINGS =================
builder.Services.AddScoped<BookingsDataAccess>();
builder.Services.AddScoped<BookingsBusiness>();

// ================= HOTEL AMENITIES =================
builder.Services.AddScoped<HotelAmenitiesDataAccess>();
builder.Services.AddScoped<HotelAmenitiesBusiness>();

// Swagger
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