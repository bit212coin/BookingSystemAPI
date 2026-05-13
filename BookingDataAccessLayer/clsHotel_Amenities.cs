using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class HotelAmenityDTO
    {
        public int HotelId { get; set; }
        public int AmenityId { get; set; }
    }

    public class HotelAmenitiesDataAccess
    {
        private readonly string _connectionString;

        public HotelAmenitiesDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<HotelAmenityDTO> GetAll()
        {
            List<HotelAmenityDTO> list = new List<HotelAmenityDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Hotel_Amenities";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new HotelAmenityDTO
                    {
                        HotelId = (int)reader["HotelId"],
                        AmenityId = (int)reader["AmenityId"]
                    });
                }
            }

            return list;
        }

        public int Add(HotelAmenityDTO item)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Hotel_Amenities (HotelId, AmenityId)
                    VALUES (@HotelId, @AmenityId)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@HotelId", item.HotelId);
                cmd.Parameters.AddWithValue("@AmenityId", item.AmenityId);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int hotelId, int amenityId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    DELETE FROM Hotel_Amenities
                    WHERE HotelId = @HotelId AND AmenityId = @AmenityId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@HotelId", hotelId);
                cmd.Parameters.AddWithValue("@AmenityId", amenityId);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}