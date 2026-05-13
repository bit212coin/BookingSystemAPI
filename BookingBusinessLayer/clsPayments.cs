using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class PaymentsBusiness
    {
        private readonly PaymentsDataAccess _dataAccess;

        public PaymentsBusiness(PaymentsDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<PaymentDTO> GetAllPayments()
        {
            return _dataAccess.GetAllPayments();
        }

        public PaymentDTO GetPaymentById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetPaymentById(id);
        }

        public int AddPayment(PaymentDTO payment)
        {
            if (payment == null)
                return -1;

            if (payment.BookingId <= 0)
                return -1;

            if (payment.Amount <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod))
                return -1;

            // default logic
            if (string.IsNullOrWhiteSpace(payment.PaymentStatus))
                payment.PaymentStatus = "Pending";

            payment.PaymentDate = DateTime.Now;

            return _dataAccess.AddPayment(payment);
        }

        public int UpdatePayment(PaymentDTO payment)
        {
            if (payment == null || payment.PaymentId <= 0)
                return -1;

            if (payment.Amount <= 0)
                return -1;

            return _dataAccess.UpdatePayment(payment);
        }

        public int DeletePayment(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeletePayment(id);
        }

        // ================= BUSINESS LOGIC =================

        // تأكيد الدفع
        public PaymentDTO ConfirmPayment(PaymentDTO payment)
        {
            if (payment == null || payment.PaymentId <= 0)
                return null;

            payment.PaymentStatus = "Paid";

            _dataAccess.UpdatePayment(payment);

            return payment;
        }

        public PaymentDTO FailPayment(PaymentDTO payment)
        {
            if (payment == null || payment.PaymentId <= 0)
                return null;

            payment.PaymentStatus = "Failed";

            _dataAccess.UpdatePayment(payment);

            return payment;
        }
    }
}