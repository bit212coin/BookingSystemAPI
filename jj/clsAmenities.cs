using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class AmenityDTO
    {
        public int AmenityId { get; set; }
        public string Name { get; set; }
    }

    public class AmenitiesDataAccess
    {
        private readonly string _connectionString;

        public AmenitiesDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<AmenityDTO> GetAllAmenities()
        {
            List<AmenityDTO> list = new List<AmenityDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Amenities";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new AmenityDTO
                    {
                        AmenityId = (int)reader["AmenityId"],
                        Name = reader["Name"].ToString()
                    });
                }
            }

            return list;
        }

        public AmenityDTO GetAmenityById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Amenities WHERE AmenityId = @AmenityId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AmenityId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new AmenityDTO
                    {
                        AmenityId = (int)reader["AmenityId"],
                        Name = reader["Name"].ToString()
                    };
                }
            }

            return null;
        }

        public int AddAmenity(AmenityDTO amenity)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Amenities (Name)
                    VALUES (@Name)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", amenity.Name);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateAmenity(AmenityDTO amenity)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Amenities SET
                        Name = @Name
                    WHERE AmenityId = @AmenityId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@AmenityId", amenity.AmenityId);
                cmd.Parameters.AddWithValue("@Name", amenity.Name);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteAmenity(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Amenities WHERE AmenityId = @AmenityId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AmenityId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}