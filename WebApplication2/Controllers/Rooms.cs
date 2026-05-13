using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;

namespace BookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly RoomsBusiness _roomsBusiness;

        public RoomsController(RoomsBusiness roomsBusiness)
        {
            _roomsBusiness = roomsBusiness;
        }

        [HttpGet]
        public IActionResult GetAllRooms()
        {
            var rooms = _roomsBusiness.GetAllRooms();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public IActionResult GetRoomById(int id)
        {
            var room = _roomsBusiness.GetRoomById(id);

            if (room == null)
                return NotFound("Room not found");

            return Ok(room);
        }

        [HttpPost]
        public IActionResult AddRoom([FromBody] RoomDTO room)
        {
            if (room == null)
                return BadRequest("Invalid room data");

            var result = _roomsBusiness.AddRoom(room);

            if (result <= 0)
                return BadRequest("Failed to add room");

            return Ok("Room added successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRoom(int id, [FromBody] RoomDTO room)
        {
            if (room == null || id != room.RoomId)
                return BadRequest("Invalid data");

            var result = _roomsBusiness.UpdateRoom(room);

            if (result <= 0)
                return BadRequest("Failed to update room");

            return Ok("Room updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRoom(int id)
        {
            var result = _roomsBusiness.DeleteRoom(id);

            if (result <= 0)
                return BadRequest("Failed to delete room");

            return Ok("Room deleted successfully");
        }
    }
}