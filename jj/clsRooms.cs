using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class RoomDTO
    {
        public int RoomId { get; set; }
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public string RoomNumber { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class RoomsDataAccess
    {
        private readonly string _connectionString;

        public RoomsDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<RoomDTO> GetAllRooms()
        {
            List<RoomDTO> rooms = new List<RoomDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Rooms";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rooms.Add(new RoomDTO
                    {
                        RoomId = (int)reader["RoomId"],
                        HotelId = (int)reader["HotelId"],
                        RoomTypeId = (int)reader["RoomTypeId"],
                        RoomNumber = reader["RoomNumber"].ToString(),
                        IsAvailable = (bool)reader["IsAvailable"]
                    });
                }
            }

            return rooms;
        }

        public RoomDTO GetRoomById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Rooms WHERE RoomId = @RoomId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new RoomDTO
                    {
                        RoomId = (int)reader["RoomId"],
                        HotelId = (int)reader["HotelId"],
                        RoomTypeId = (int)reader["RoomTypeId"],
                        RoomNumber = reader["RoomNumber"].ToString(),
                        IsAvailable = (bool)reader["IsAvailable"]
                    };
                }
            }

            return null;
        }

        public int AddRoom(RoomDTO room)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Rooms
                    (HotelId, RoomTypeId, RoomNumber, IsAvailable)
                    VALUES
                    (@HotelId, @RoomTypeId, @RoomNumber, @IsAvailable)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@HotelId", room.HotelId);
                cmd.Parameters.AddWithValue("@RoomTypeId", room.RoomTypeId);
                cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                cmd.Parameters.AddWithValue("@IsAvailable", room.IsAvailable);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateRoom(RoomDTO room)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Rooms SET
                        HotelId = @HotelId,
                        RoomTypeId = @RoomTypeId,
                        RoomNumber = @RoomNumber,
                        IsAvailable = @IsAvailable
                    WHERE RoomId = @RoomId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@RoomId", room.RoomId);
                cmd.Parameters.AddWithValue("@HotelId", room.HotelId);
                cmd.Parameters.AddWithValue("@RoomTypeId", room.RoomTypeId);
                cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                cmd.Parameters.AddWithValue("@IsAvailable", room.IsAvailable);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteRoom(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Rooms WHERE RoomId = @RoomId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}