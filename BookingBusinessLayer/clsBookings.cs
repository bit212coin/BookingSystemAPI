using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class BookingsBusiness
    {
        private readonly BookingsDataAccess _dataAccess;

        public BookingsBusiness(BookingsDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<BookingDTO> GetAllBookings()
        {
            return _dataAccess.GetAllBookings();
        }

        public BookingDTO GetBookingById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetBookingById(id);
        }

        public int AddBooking(BookingDTO booking)
        {
            if (booking == null)
                return -1;

            if (booking.UserId <= 0 || booking.RoomId <= 0)
                return -1;

            if (booking.CheckInDate >= booking.CheckOutDate)
                return -1;

            // Default status
            if (string.IsNullOrWhiteSpace(booking.Status))
                booking.Status = "Pending";

            // Calculate days
            int days = (booking.CheckOutDate - booking.CheckInDate).Days;

            if (days <= 0)
                return -1;

            // لو ما انحسب السعر بالـ API نحسبه هنا
            if (booking.TotalPrice <= 0)
            {
                // مبدئياً نخليه بدون RoomType ربط (تقدر تطوره لاحقاً)
                booking.TotalPrice = booking.TotalPrice;
            }

            return _dataAccess.AddBooking(booking);
        }

        public int UpdateBooking(BookingDTO booking)
        {
            if (booking == null || booking.BookingId <= 0)
                return -1;

            if (booking.CheckInDate >= booking.CheckOutDate)
                return -1;

            return _dataAccess.UpdateBooking(booking);
        }

        public int DeleteBooking(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteBooking(id);
        }

        public bool IsRoomAvailable(List<BookingDTO> bookings, int roomId, DateTime checkIn, DateTime checkOut)
        {
            foreach (var b in bookings)
            {
                if (b.RoomId == roomId && b.Status != "Cancelled")
                {
                    bool overlap =
                        checkIn < b.CheckOutDate &&
                        checkOut > b.CheckInDate;

                    if (overlap)
                        return false;
                }
            }

            return true;
        }

        public int ConfirmBooking(BookingDTO booking)
        {
            if (booking == null || booking.BookingId <= 0)
                return -1;

            booking.Status = "Confirmed";

            return _dataAccess.UpdateBooking(booking);
        }

        public int CancelBooking(BookingDTO booking)
        {
            if (booking == null || booking.BookingId <= 0)
                return -1;

            booking.Status = "Cancelled";

            return _dataAccess.UpdateBooking(booking);
        }

        public int GetNumberOfNights(DateTime checkIn, DateTime checkOut)
        {
            return (checkOut - checkIn).Days;
        }
    }
}