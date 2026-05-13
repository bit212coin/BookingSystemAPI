using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class RoomsBusiness
    {
        private readonly RoomsDataAccess _dataAccess;

        public RoomsBusiness(RoomsDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<RoomDTO> GetAllRooms()
        {
            return _dataAccess.GetAllRooms();
        }

        public RoomDTO GetRoomById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetRoomById(id);
        }

        public int AddRoom(RoomDTO room)
        {
            if (room == null)
                return -1;

            if (room.HotelId <= 0 || room.RoomTypeId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(room.RoomNumber))
                return -1;

            return _dataAccess.AddRoom(room);
        }

        public int UpdateRoom(RoomDTO room)
        {
            if (room == null || room.RoomId <= 0)
                return -1;

            return _dataAccess.UpdateRoom(room);
        }

        public int DeleteRoom(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteRoom(id);
        }
    }
}