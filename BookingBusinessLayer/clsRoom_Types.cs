using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class RoomTypesBusiness
    {
        private readonly RoomTypesDataAccess _dataAccess;

        public RoomTypesBusiness(RoomTypesDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<RoomTypeDTO> GetAllRoomTypes()
        {
            return _dataAccess.GetAllRoomTypes();
        }

        public RoomTypeDTO GetRoomTypeById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetRoomTypeById(id);
        }

        public int AddRoomType(RoomTypeDTO type)
        {
            if (type == null)
                return -1;

            if (string.IsNullOrWhiteSpace(type.TypeName))
                return -1;

            if (type.PricePerNight <= 0 || type.Capacity <= 0)
                return -1;

            return _dataAccess.AddRoomType(type);
        }

        public int UpdateRoomType(RoomTypeDTO type)
        {
            if (type == null || type.RoomTypeId <= 0)
                return -1;

            return _dataAccess.UpdateRoomType(type);
        }

        public int DeleteRoomType(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteRoomType(id);
        }

        // ================= BUSINESS LOGIC (IMPORTANT) =================

        // حساب السعر بعدد الأيام
        public decimal CalculatePrice(int roomTypeId, int numberOfNights)
        {
            if (roomTypeId <= 0 || numberOfNights <= 0)
                return 0;

            var type = _dataAccess.GetRoomTypeById(roomTypeId);

            if (type == null)
                return 0;

            return type.PricePerNight * numberOfNights;
        }
    }
}