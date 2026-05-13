using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } 
    }

    public class BookingsDataAccess
    {
        private readonly string _connectionString;

        public BookingsDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<BookingDTO> GetAllBookings()
        {
            List<BookingDTO> list = new List<BookingDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Bookings";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new BookingDTO
                    {
                        BookingId = (int)reader["BookingId"],
                        UserId = (int)reader["UserId"],
                        RoomId = (int)reader["RoomId"],
                        CheckInDate = (DateTime)reader["CheckInDate"],
                        CheckOutDate = (DateTime)reader["CheckOutDate"],
                        TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return list;
        }

        public BookingDTO GetBookingById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Bookings WHERE BookingId = @BookingId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new BookingDTO
                    {
                        BookingId = (int)reader["BookingId"],
                        UserId = (int)reader["UserId"],
                        RoomId = (int)reader["RoomId"],
                        CheckInDate = (DateTime)reader["CheckInDate"],
                        CheckOutDate = (DateTime)reader["CheckOutDate"],
                        TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                        Status = reader["Status"].ToString()
                    };
                }
            }

            return null;
        }

        public int AddBooking(BookingDTO booking)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Bookings
                    (UserId, RoomId, CheckInDate, CheckOutDate, TotalPrice, Status)
                    VALUES
                    (@UserId, @RoomId, @CheckInDate, @CheckOutDate, @TotalPrice, @Status)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@UserId", booking.UserId);
                cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);
                cmd.Parameters.AddWithValue("@CheckInDate", booking.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOutDate", booking.CheckOutDate);
                cmd.Parameters.AddWithValue("@TotalPrice", booking.TotalPrice);
                cmd.Parameters.AddWithValue("@Status", booking.Status);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateBooking(BookingDTO booking)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Bookings SET
                        UserId = @UserId,
                        RoomId = @RoomId,
                        CheckInDate = @CheckInDate,
                        CheckOutDate = @CheckOutDate,
                        TotalPrice = @TotalPrice,
                        Status = @Status
                    WHERE BookingId = @BookingId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@BookingId", booking.BookingId);
                cmd.Parameters.AddWithValue("@UserId", booking.UserId);
                cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);
                cmd.Parameters.AddWithValue("@CheckInDate", booking.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOutDate", booking.CheckOutDate);
                cmd.Parameters.AddWithValue("@TotalPrice", booking.TotalPrice);
                cmd.Parameters.AddWithValue("@Status", booking.Status);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteBooking(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Bookings WHERE BookingId = @BookingId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}