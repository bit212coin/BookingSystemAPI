using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class HotelAmenitiesBusiness
    {
        private readonly HotelAmenitiesDataAccess _dataAccess;

        public HotelAmenitiesBusiness(HotelAmenitiesDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<HotelAmenityDTO> GetAll()
        {
            return _dataAccess.GetAll();
        }

        public int Add(HotelAmenityDTO item)
        {
            if (item == null)
                return -1;

            if (item.HotelId <= 0 || item.AmenityId <= 0)
                return -1;

            return _dataAccess.Add(item);
        }

        public int Delete(int hotelId, int amenityId)
        {
            if (hotelId <= 0 || amenityId <= 0)
                return -1;

            return _dataAccess.Delete(hotelId, amenityId);
        }

        public bool IsAlreadyAssigned(List<HotelAmenityDTO> list, int hotelId, int amenityId)
        {
            if (list == null)
                return false;

            foreach (var item in list)
            {
                if (item.HotelId == hotelId && item.AmenityId == amenityId)
                    return true;
            }

            return false;
        }
    }
}