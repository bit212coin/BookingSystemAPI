using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class RoomTypeDTO
    {
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; }
        public decimal PricePerNight { get; set; }
        public int Capacity { get; set; }
    }

    public class RoomTypesDataAccess
    {
        private readonly string _connectionString;

        public RoomTypesDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<RoomTypeDTO> GetAllRoomTypes()
        {
            List<RoomTypeDTO> types = new List<RoomTypeDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Room_Types";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    types.Add(new RoomTypeDTO
                    {
                        RoomTypeId = (int)reader["RoomTypeId"],
                        TypeName = reader["TypeName"].ToString(),
                        PricePerNight = Convert.ToDecimal(reader["PricePerNight"]),
                        Capacity = (int)reader["Capacity"]
                    });
                }
            }

            return types;
        }

        public RoomTypeDTO GetRoomTypeById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Room_Types WHERE RoomTypeId = @RoomTypeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomTypeId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new RoomTypeDTO
                    {
                        RoomTypeId = (int)reader["RoomTypeId"],
                        TypeName = reader["TypeName"].ToString(),
                        PricePerNight = Convert.ToDecimal(reader["PricePerNight"]),
                        Capacity = (int)reader["Capacity"]
                    };
                }
            }

            return null;
        }

        public int AddRoomType(RoomTypeDTO type)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Room_Types
                    (TypeName, PricePerNight, Capacity)
                    VALUES
                    (@TypeName, @PricePerNight, @Capacity)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@TypeName", type.TypeName);
                cmd.Parameters.AddWithValue("@PricePerNight", type.PricePerNight);
                cmd.Parameters.AddWithValue("@Capacity", type.Capacity);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateRoomType(RoomTypeDTO type)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Room_Types SET
                        TypeName = @TypeName,
                        PricePerNight = @PricePerNight,
                        Capacity = @Capacity
                    WHERE RoomTypeId = @RoomTypeId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@RoomTypeId", type.RoomTypeId);
                cmd.Parameters.AddWithValue("@TypeName", type.TypeName);
                cmd.Parameters.AddWithValue("@PricePerNight", type.PricePerNight);
                cmd.Parameters.AddWithValue("@Capacity", type.Capacity);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteRoomType(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Room_Types WHERE RoomTypeId = @RoomTypeId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomTypeId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}