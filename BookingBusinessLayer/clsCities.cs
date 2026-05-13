using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class CitiesBusiness
    {
        private readonly CitiesDataAccess _dataAccess;

        public CitiesBusiness(CitiesDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<CityDTO> GetAllCities()
        {
            return _dataAccess.GetAllCities();
        }

        public CityDTO GetCityById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetCityById(id);
        }

        public int AddCity(CityDTO city)
        {
            if (city == null)
                return -1;

            if (string.IsNullOrWhiteSpace(city.CityName) ||
                string.IsNullOrWhiteSpace(city.Country))
                return -1;

            return _dataAccess.AddCity(city);
        }

        public int UpdateCity(CityDTO city)
        {
            if (city == null || city.CityId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(city.CityName) ||
                string.IsNullOrWhiteSpace(city.Country))
                return -1;

            return _dataAccess.UpdateCity(city);
        }

        public int DeleteCity(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteCity(id);
        }

        public bool CanDeleteCity(List<HotelDTO> hotels, int cityId)
        {
            if (hotels == null)
                return true;

            foreach (var hotel in hotels)
            {
                if (hotel.CityId == cityId)
                    return false;
            }

            return true;
        }
    }
}