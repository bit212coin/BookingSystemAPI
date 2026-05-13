using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly RoomTypesBusiness _roomTypesBusiness;

        public RoomTypesController(RoomTypesBusiness roomTypesBusiness)
        {
            _roomTypesBusiness = roomTypesBusiness;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<RoomTypeDTO>> GetAllRoomTypes()
        {
            var roomTypes = _roomTypesBusiness.GetAllRoomTypes();

            return Ok(roomTypes);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<RoomTypeDTO> GetRoomTypeById(int id)
        {
            var roomType = _roomTypesBusiness.GetRoomTypeById(id);

            if (roomType == null)
                return NotFound("Room Type not found");

            return Ok(roomType);
        }

        // ================= ADD =================
        [HttpPost]
        public ActionResult AddRoomType(RoomTypeDTO type)
        {
            int result = _roomTypesBusiness.AddRoomType(type);

            if (result <= 0)
                return BadRequest("Invalid Room Type data");

            return Ok(new
            {
                Message = "Room Type added successfully",
                RoomTypeId = result
            });
        }

        // ================= UPDATE =================
        [HttpPut]
        public ActionResult UpdateRoomType(RoomTypeDTO type)
        {
            int result = _roomTypesBusiness.UpdateRoomType(type);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok("Room Type updated successfully");
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public ActionResult DeleteRoomType(int id)
        {
            int result = _roomTypesBusiness.DeleteRoomType(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok("Room Type deleted successfully");
        }

        // ================= CALCULATE PRICE =================
        [HttpGet("CalculatePrice")]
        public ActionResult CalculatePrice(int roomTypeId, int numberOfNights)
        {
            decimal totalPrice = _roomTypesBusiness.CalculatePrice(roomTypeId, numberOfNights);

            if (totalPrice <= 0)
                return BadRequest("Invalid data");

            return Ok(new
            {
                RoomTypeId = roomTypeId,
                NumberOfNights = numberOfNights,
                TotalPrice = totalPrice
            });
        }
    }
}