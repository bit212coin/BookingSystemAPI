using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public int HotelId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewsDataAccess
    {
        private readonly string _connectionString;

        public ReviewsDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<ReviewDTO> GetAllReviews()
        {
            List<ReviewDTO> reviews = new List<ReviewDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Reviews";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    reviews.Add(new ReviewDTO
                    {
                        ReviewId = (int)reader["ReviewId"],
                        UserId = (int)reader["UserId"],
                        HotelId = (int)reader["HotelId"],
                        Rating = (int)reader["Rating"],
                        Comment = reader["Comment"].ToString(),
                        CreatedAt = (DateTime)reader["CreatedAt"]
                    });
                }
            }

            return reviews;
        }

        public ReviewDTO GetReviewById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Reviews WHERE ReviewId = @ReviewId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ReviewId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new ReviewDTO
                    {
                        ReviewId = (int)reader["ReviewId"],
                        UserId = (int)reader["UserId"],
                        HotelId = (int)reader["HotelId"],
                        Rating = (int)reader["Rating"],
                        Comment = reader["Comment"].ToString(),
                        CreatedAt = (DateTime)reader["CreatedAt"]
                    };
                }
            }

            return null;
        }

        public int AddReview(ReviewDTO review)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Reviews
                    (UserId, HotelId, Rating, Comment, CreatedAt)
                    VALUES
                    (@UserId, @HotelId, @Rating, @Comment, @CreatedAt)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@UserId", review.UserId);
                cmd.Parameters.AddWithValue("@HotelId", review.HotelId);
                cmd.Parameters.AddWithValue("@Rating", review.Rating);
                cmd.Parameters.AddWithValue("@Comment", review.Comment);
                cmd.Parameters.AddWithValue("@CreatedAt", review.CreatedAt);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateReview(ReviewDTO review)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Reviews SET
                        UserId = @UserId,
                        HotelId = @HotelId,
                        Rating = @Rating,
                        Comment = @Comment
                    WHERE ReviewId = @ReviewId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ReviewId", review.ReviewId);
                cmd.Parameters.AddWithValue("@UserId", review.UserId);
                cmd.Parameters.AddWithValue("@HotelId", review.HotelId);
                cmd.Parameters.AddWithValue("@Rating", review.Rating);
                cmd.Parameters.AddWithValue("@Comment", review.Comment);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteReview(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Reviews WHERE ReviewId = @ReviewId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ReviewId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}