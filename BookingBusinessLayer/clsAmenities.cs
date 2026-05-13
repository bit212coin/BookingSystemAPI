using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class AmenitiesBusiness
    {
        private readonly AmenitiesDataAccess _dataAccess;

        public AmenitiesBusiness(AmenitiesDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<AmenityDTO> GetAllAmenities()
        {
            return _dataAccess.GetAllAmenities();
        }

        public AmenityDTO GetAmenityById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetAmenityById(id);
        }

        public int AddAmenity(AmenityDTO amenity)
        {
            if (amenity == null)
                return -1;

            if (string.IsNullOrWhiteSpace(amenity.Name))
                return -1;

            return _dataAccess.AddAmenity(amenity);
        }

        public int UpdateAmenity(AmenityDTO amenity)
        {
            if (amenity == null || amenity.AmenityId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(amenity.Name))
                return -1;

            return _dataAccess.UpdateAmenity(amenity);
        }

        public int DeleteAmenity(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteAmenity(id);
        }

        public bool IsDuplicateName(List<AmenityDTO> list, string name)
        {
            if (list == null || string.IsNullOrWhiteSpace(name))
                return false;

            foreach (var item in list)
            {
                if (item.Name.Trim().ToLower() == name.Trim().ToLower())
                    return true;
            }

            return false;
        }
    }
}