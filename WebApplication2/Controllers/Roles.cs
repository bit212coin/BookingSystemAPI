using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RolesBusiness _rolesBusiness;

        public RolesController(RolesBusiness rolesBusiness)
        {
            _rolesBusiness = rolesBusiness;
        }

        [HttpGet]
        public ActionResult<List<RoleDTO>> GetAllRoles()
        {
            var roles = _rolesBusiness.GetAllRoles();

            return Ok(roles);
        }

        [HttpGet("{id}")]
        public ActionResult<RoleDTO> GetRoleById(int id)
        {
            var role = _rolesBusiness.GetRoleById(id);

            if (role == null)
                return NotFound("Role not found");

            return Ok(role);
        }

        [HttpPost]
        public ActionResult AddRole(RoleDTO role)
        {
            int result = _rolesBusiness.AddRole(role);

            if (result <= 0)
                return BadRequest("Invalid role data");

            return Ok(new
            {
                Message = "Role added successfully",
                RoleId = result
            });
        }

        [HttpPut]
        public ActionResult UpdateRole(RoleDTO role)
        {
            int result = _rolesBusiness.UpdateRole(role);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok("Role updated successfully");
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteRole(int id)
        {
            int result = _rolesBusiness.DeleteRole(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok("Role deleted successfully");
        }
    }
}