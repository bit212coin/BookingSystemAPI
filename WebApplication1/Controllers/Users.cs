using Microsoft.AspNetCore.Mvc;
using BookingBusinessLayer;
using BookingDataAccessLayer;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UsersBusiness _usersBusiness;

        public UsersController(UsersBusiness usersBusiness)
        {
            _usersBusiness = usersBusiness;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers()
        {
            var users = _usersBusiness.GetAllUsers();

            if (users == null || !users.Any())
                return NotFound("No users found.");

            return Ok(users);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<UserDTO> GetUserById(int id)
        {
            var user = _usersBusiness.GetUserById(id);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // ================= ADD USER =================
        [HttpPost]
        public ActionResult AddUser(UserDTO user)
        {
            int newUserId = _usersBusiness.AddUser(user);

            if (newUserId <= 0)
                return BadRequest("Failed to add user.");

            return Ok(new
            {
                Message = "User added successfully",
                UserId = newUserId
            });
        }

        // ================= UPDATE USER =================
        [HttpPut("{id}")]
        public ActionResult UpdateUser(int id, UserDTO user)
        {
            if (id != user.UserId)
                return BadRequest("ID mismatch.");

            int result = _usersBusiness.UpdateUser(user);

            if (result <= 0)
                return BadRequest("Failed to update user.");

            return Ok("User updated successfully.");
        }

        // ================= DELETE USER =================
        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            int result = _usersBusiness.DeleteUser(id);

            if (result <= 0)
                return BadRequest("Failed to delete user.");

            return Ok("User deleted successfully.");
        }
    }
}