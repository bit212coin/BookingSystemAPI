using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookingDataAccessLayer
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
    }

    public class PaymentsDataAccess
    {
        private readonly string _connectionString;

        public PaymentsDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<PaymentDTO> GetAllPayments()
        {
            List<PaymentDTO> payments = new List<PaymentDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Payments";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    payments.Add(new PaymentDTO
                    {
                        PaymentId = (int)reader["PaymentId"],
                        BookingId = (int)reader["BookingId"],
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        PaymentMethod = reader["PaymentMethod"].ToString(),
                        PaymentStatus = reader["PaymentStatus"].ToString(),
                        PaymentDate = (DateTime)reader["PaymentDate"]
                    });
                }
            }

            return payments;
        }

        public PaymentDTO GetPaymentById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Payments WHERE PaymentId = @PaymentId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PaymentId", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new PaymentDTO
                    {
                        PaymentId = (int)reader["PaymentId"],
                        BookingId = (int)reader["BookingId"],
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        PaymentMethod = reader["PaymentMethod"].ToString(),
                        PaymentStatus = reader["PaymentStatus"].ToString(),
                        PaymentDate = (DateTime)reader["PaymentDate"]
                    };
                }
            }

            return null;
        }

        public int AddPayment(PaymentDTO payment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Payments
                    (BookingId, Amount, PaymentMethod, PaymentStatus, PaymentDate)
                    VALUES
                    (@BookingId, @Amount, @PaymentMethod, @PaymentStatus, @PaymentDate)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@BookingId", payment.BookingId);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@PaymentStatus", payment.PaymentStatus);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdatePayment(PaymentDTO payment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Payments SET
                        BookingId = @BookingId,
                        Amount = @Amount,
                        PaymentMethod = @PaymentMethod,
                        PaymentStatus = @PaymentStatus
                    WHERE PaymentId = @PaymentId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@PaymentId", payment.PaymentId);
                cmd.Parameters.AddWithValue("@BookingId", payment.BookingId);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@PaymentStatus", payment.PaymentStatus);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeletePayment(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Payments WHERE PaymentId = @PaymentId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PaymentId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}