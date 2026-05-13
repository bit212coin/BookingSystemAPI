using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmenitiesController : ControllerBase
    {
        private readonly AmenitiesBusiness _business;

        public AmenitiesController(AmenitiesBusiness business)
        {
            _business = business;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<AmenityDTO>> GetAllAmenities()
        {
            var amenities = _business.GetAllAmenities();
            return Ok(amenities);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<AmenityDTO> GetAmenityById(int id)
        {
            var amenity = _business.GetAmenityById(id);

            if (amenity == null)
                return NotFound("Amenity not found");

            return Ok(amenity);
        }

        // ================= ADD =================
        [HttpPost]
        public ActionResult AddAmenity([FromBody] AmenityDTO amenity)
        {
            if (amenity == null)
                return BadRequest("Invalid amenity data");

            int result = _business.AddAmenity(amenity);

            if (result <= 0)
                return BadRequest("Failed to add amenity");

            return Ok(new
            {
                Message = "Amenity added successfully",
                Id = result
            });
        }

        // ================= UPDATE =================
        [HttpPut]
        public ActionResult UpdateAmenity([FromBody] AmenityDTO amenity)
        {
            if (amenity == null)
                return BadRequest("Invalid amenity data");

            int result = _business.UpdateAmenity(amenity);

            if (result <= 0)
                return BadRequest("Failed to update amenity");

            return Ok("Amenity updated successfully");
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public ActionResult DeleteAmenity(int id)
        {
            int result = _business.DeleteAmenity(id);

            if (result <= 0)
                return NotFound("Amenity not found");

            return Ok("Amenity deleted successfully");
        }
    }
}
