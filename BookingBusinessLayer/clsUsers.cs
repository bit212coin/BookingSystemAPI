using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class UsersBusiness
    {
        private readonly UsersDataAccess _dataAccess;

        public UsersBusiness(UsersDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<UserDTO> GetAllUsers()
        {
            return _dataAccess.GetAllUsers();
        }

        public UserDTO GetUserById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetUserById(id);
        }

        public int AddUser(UserDTO user)
        {
            if (user == null)
                return -1;

            if (string.IsNullOrWhiteSpace(user.FullName) ||
                string.IsNullOrWhiteSpace(user.Email) ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
                return -1;

            user.CreatedAt = DateTime.Now;

            return _dataAccess.AddUser(user);
        }

        public int UpdateUser(UserDTO user)
        {
            if (user == null || user.UserId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(user.FullName) ||
                string.IsNullOrWhiteSpace(user.Email))
                return -1;

            return _dataAccess.UpdateUser(user);
        }

        public int DeleteUser(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteUser(id);
        }
    }
}