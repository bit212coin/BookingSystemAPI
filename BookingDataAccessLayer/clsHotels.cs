using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class HotelDTO
    {
        public int HotelId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public int CityId { get; set; }
        public int StarRating { get; set; }
        public int OwnerId { get; set; }
    }

    public class HotelsDataAccess
    {
        private readonly string _connectionString;

        public HotelsDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<HotelDTO> GetAllHotels()
        {
            List<HotelDTO> hotels = new List<HotelDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Hotels";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    hotels.Add(new HotelDTO
                    {
                        HotelId = (int)reader["HotelId"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Address = reader["Address"].ToString(),
                        CityId = (int)reader["CityId"],
                        StarRating = (int)reader["StarRating"],
                        OwnerId = (int)reader["OwnerId"]
                    });
                }
            }

            return hotels;
        }

        public HotelDTO GetHotelById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Hotels WHERE HotelId = @HotelId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HotelId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new HotelDTO
                    {
                        HotelId = (int)reader["HotelId"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Address = reader["Address"].ToString(),
                        CityId = (int)reader["CityId"],
                        StarRating = (int)reader["StarRating"],
                        OwnerId = (int)reader["OwnerId"]
                    };
                }
            }

            return null;
        }

        public int AddHotel(HotelDTO hotel)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Hotels
                    (Name, Description, Address, CityId, StarRating, OwnerId)
                    VALUES
                    (@Name, @Description, @Address, @CityId, @StarRating, @OwnerId)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", hotel.Name);
                cmd.Parameters.AddWithValue("@Description", hotel.Description);
                cmd.Parameters.AddWithValue("@Address", hotel.Address);
                cmd.Parameters.AddWithValue("@CityId", hotel.CityId);
                cmd.Parameters.AddWithValue("@StarRating", hotel.StarRating);
                cmd.Parameters.AddWithValue("@OwnerId", hotel.OwnerId);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateHotel(HotelDTO hotel)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Hotels SET
                        Name = @Name,
                        Description = @Description,
                        Address = @Address,
                        CityId = @CityId,
                        StarRating = @StarRating,
                        OwnerId = @OwnerId
                    WHERE HotelId = @HotelId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@HotelId", hotel.HotelId);
                cmd.Parameters.AddWithValue("@Name", hotel.Name);
                cmd.Parameters.AddWithValue("@Description", hotel.Description);
                cmd.Parameters.AddWithValue("@Address", hotel.Address);
                cmd.Parameters.AddWithValue("@CityId", hotel.CityId);
                cmd.Parameters.AddWithValue("@StarRating", hotel.StarRating);
                cmd.Parameters.AddWithValue("@OwnerId", hotel.OwnerId);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteHotel(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Hotels WHERE HotelId = @HotelId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HotelId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}