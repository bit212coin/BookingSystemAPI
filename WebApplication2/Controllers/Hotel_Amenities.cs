using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelAmenitiesController : ControllerBase
    {
        private readonly HotelAmenitiesBusiness _business;

        public HotelAmenitiesController(HotelAmenitiesBusiness business)
        {
            _business = business;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<HotelAmenityDTO>> GetAll()
        {
            var result = _business.GetAll();
            return Ok(result);
        }

        // ================= ADD =================
        [HttpPost]
        public ActionResult Add([FromBody] HotelAmenityDTO item)
        {
            if (item == null)
                return BadRequest("Invalid data");

            int result = _business.Add(item);

            if (result <= 0)
                return BadRequest("Failed to add hotel amenity");

            return Ok(new
            {
                Message = "Hotel amenity added successfully",
                Id = result
            });
        }

        // ================= DELETE =================
        [HttpDelete("{hotelId}/{amenityId}")]
        public ActionResult Delete(int hotelId, int amenityId)
        {
            int result = _business.Delete(hotelId, amenityId);

            if (result <= 0)
                return NotFound("Hotel amenity not found");

            return Ok("Hotel amenity deleted successfully");
        }
    }
}