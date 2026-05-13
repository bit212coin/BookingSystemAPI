using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly HotelsBusiness _hotelsBusiness;

        public HotelsController(HotelsBusiness hotelsBusiness)
        {
            _hotelsBusiness = hotelsBusiness;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<HotelDTO>> GetAllHotels()
        {
            var hotels = _hotelsBusiness.GetAllHotels();

            return Ok(hotels);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<HotelDTO> GetHotelById(int id)
        {
            var hotel = _hotelsBusiness.GetHotelById(id);

            if (hotel == null)
                return NotFound("Hotel not found");

            return Ok(hotel);
        }

        // ================= ADD HOTEL =================
        [HttpPost]
        public ActionResult AddHotel(HotelDTO hotel)
        {
            int result = _hotelsBusiness.AddHotel(hotel);

            if (result <= 0)
                return BadRequest("Invalid hotel data");

            return Ok(new
            {
                Message = "Hotel added successfully",
                HotelId = result
            });
        }

        // ================= UPDATE HOTEL =================
        [HttpPut]
        public ActionResult UpdateHotel(HotelDTO hotel)
        {
            int result = _hotelsBusiness.UpdateHotel(hotel);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok("Hotel updated successfully");
        }

        // ================= DELETE HOTEL =================
        [HttpDelete("{id}")]
        public ActionResult DeleteHotel(int id)
        {
            int result = _hotelsBusiness.DeleteHotel(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok("Hotel deleted successfully");
        }

        // ================= CHECK LUXURY HOTEL =================
        [HttpGet("IsLuxury/{id}")]
        public ActionResult IsLuxuryHotel(int id)
        {
            var hotel = _hotelsBusiness.GetHotelById(id);

            if (hotel == null)
                return NotFound("Hotel not found");

            bool isLuxury = _hotelsBusiness.IsLuxuryHotel(hotel);

            return Ok(new
            {
                HotelId = hotel.HotelId,
                HotelName = hotel.Name,
                IsLuxury = isLuxury
            });
        }

        // ================= UPDATE STAR RATING =================
        [HttpPut("UpdateRating")]
        public ActionResult UpdateStarRating(int hotelId, int newRating)
        {
            var hotel = _hotelsBusiness.GetHotelById(hotelId);

            if (hotel == null)
                return NotFound("Hotel not found");

            int result = _hotelsBusiness.UpdateStarRating(hotel, newRating);

            if (result <= 0)
                return BadRequest("Rating update failed");

            return Ok(new
            {
                Message = "Hotel rating updated successfully",
                HotelId = hotelId,
                NewRating = newRating
            });
        }
    }
}