using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class HotelsBusiness
    {
        private readonly HotelsDataAccess _dataAccess;

        public HotelsBusiness(HotelsDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<HotelDTO> GetAllHotels()
        {
            return _dataAccess.GetAllHotels();
        }

        public HotelDTO GetHotelById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetHotelById(id);
        }

        public int AddHotel(HotelDTO hotel)
        {
            if (hotel == null)
                return -1;

            if (string.IsNullOrWhiteSpace(hotel.Name))
                return -1;

            if (hotel.CityId <= 0 || hotel.OwnerId <= 0)
                return -1;

            if (hotel.StarRating < 1 || hotel.StarRating > 5)
                return -1;

            return _dataAccess.AddHotel(hotel);
        }

        public int UpdateHotel(HotelDTO hotel)
        {
            if (hotel == null || hotel.HotelId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(hotel.Name))
                return -1;

            return _dataAccess.UpdateHotel(hotel);
        }

        public int DeleteHotel(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteHotel(id);
        }

        // ================= BUSINESS LOGIC =================

        // التحقق من تصنيف الفندق
        public bool IsLuxuryHotel(HotelDTO hotel)
        {
            if (hotel == null)
                return false;

            return hotel.StarRating >= 4;
        }

        public int UpdateStarRating(HotelDTO hotel, int newRating)
        {
            if (hotel == null || hotel.HotelId <= 0)
                return -1;

            if (newRating < 1 || newRating > 5)
                return -1;

            hotel.StarRating = newRating;

            return _dataAccess.UpdateHotel(hotel);
        }
    }
}