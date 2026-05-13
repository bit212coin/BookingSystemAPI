using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class RolesBusiness
    {
        private readonly RolesDataAccess _dataAccess;

        public RolesBusiness(RolesDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<RoleDTO> GetAllRoles()
        {
            return _dataAccess.GetAllRoles();
        }

        public RoleDTO GetRoleById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetRoleById(id);
        }

        public int AddRole(RoleDTO role)
        {
            if (role == null)
                return -1;

            if (string.IsNullOrWhiteSpace(role.RoleName))
                return -1;

            return _dataAccess.AddRole(role);
        }

        public int UpdateRole(RoleDTO role)
        {
            if (role == null || role.RoleId <= 0)
                return -1;

            if (string.IsNullOrWhiteSpace(role.RoleName))
                return -1;

            return _dataAccess.UpdateRole(role);
        }

        public int DeleteRole(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteRole(id);
        }
    }
}