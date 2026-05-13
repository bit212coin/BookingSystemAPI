using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class CityDTO
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Country { get; set; }
    }

    public class CitiesDataAccess
    {
        private readonly string _connectionString;

        public CitiesDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<CityDTO> GetAllCities()
        {
            List<CityDTO> cities = new List<CityDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Cities";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cities.Add(new CityDTO
                    {
                        CityId = (int)reader["CityId"],
                        CityName = reader["CityName"].ToString(),
                        Country = reader["Country"].ToString()
                    });
                }
            }

            return cities;
        }

        public CityDTO GetCityById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Cities WHERE CityId = @CityId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CityId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new CityDTO
                    {
                        CityId = (int)reader["CityId"],
                        CityName = reader["CityName"].ToString(),
                        Country = reader["Country"].ToString()
                    };
                }
            }

            return null;
        }

        public int AddCity(CityDTO city)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Cities (CityName, Country)
                    VALUES (@CityName, @Country)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CityName", city.CityName);
                cmd.Parameters.AddWithValue("@Country", city.Country);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateCity(CityDTO city)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Cities SET
                        CityName = @CityName,
                        Country = @Country
                    WHERE CityId = @CityId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CityId", city.CityId);
                cmd.Parameters.AddWithValue("@CityName", city.CityName);
                cmd.Parameters.AddWithValue("@Country", city.Country);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteCity(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Cities WHERE CityId = @CityId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CityId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}