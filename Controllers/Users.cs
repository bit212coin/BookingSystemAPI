using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using BookingBusinessLayer;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UsersBusiness _business;

        public UsersController(UsersBusiness business)
        {
            _business = business;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<BookingDataAccessLayer.UserDTO>> GetAll()
        {
            return Ok(_business.GetAllUsers());
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<BookingDataAccessLayer.UserDTO> GetById(int id)
        {
            var user = _business.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        // ================= ADD =================
        [HttpPost]
        public ActionResult Add(BookingDataAccessLayer.UserDTO user)
        {
            var result = _business.AddUser(user);

            if (result <= 0)
                return BadRequest("Invalid user data");

            return Ok(new { message = "User added successfully" });
        }

        // ================= UPDATE =================
        [HttpPut]
        public ActionResult Update(BookingDataAccessLayer.UserDTO user)
        {
            var result = _business.UpdateUser(user);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok(new { message = "User updated successfully" });
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var result = _business.DeleteUser(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok(new { message = "User deleted successfully" });
        }
    }
}