using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly BookingsBusiness _business;

        public BookingsController(BookingsBusiness business)
        {
            _business = business;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<BookingDTO>> GetAllBookings()
        {
            var bookings = _business.GetAllBookings();
            return Ok(bookings);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<BookingDTO> GetBookingById(int id)
        {
            var booking = _business.GetBookingById(id);

            if (booking == null)
                return NotFound("Booking not found");

            return Ok(booking);
        }

        // ================= ADD BOOKING =================
        [HttpPost]
        public ActionResult AddBooking([FromBody] BookingDTO booking)
        {
            if (booking == null)
                return BadRequest("Invalid booking data");

            int result = _business.AddBooking(booking);

            if (result <= 0)
                return BadRequest("Failed to add booking");

            return Ok(new
            {
                Message = "Booking added successfully",
                Id = result
            });
        }

        // ================= UPDATE BOOKING =================
        [HttpPut]
        public ActionResult UpdateBooking([FromBody] BookingDTO booking)
        {
            if (booking == null)
                return BadRequest("Invalid booking data");

            int result = _business.UpdateBooking(booking);

            if (result <= 0)
                return BadRequest("Failed to update booking");

            return Ok("Booking updated successfully");
        }

        // ================= DELETE BOOKING =================
        [HttpDelete("{id}")]
        public ActionResult DeleteBooking(int id)
        {
            int result = _business.DeleteBooking(id);

            if (result <= 0)
                return NotFound("Booking not found");

            return Ok("Booking deleted successfully");
        }

        // ================= CONFIRM BOOKING =================
        [HttpPut("confirm")]
        public ActionResult ConfirmBooking([FromBody] BookingDTO booking)
        {
            int result = _business.ConfirmBooking(booking);

            if (result <= 0)
                return BadRequest("Failed to confirm booking");

            return Ok("Booking confirmed successfully");
        }

        // ================= CANCEL BOOKING =================
        [HttpPut("cancel")]
        public ActionResult CancelBooking([FromBody] BookingDTO booking)
        {
            int result = _business.CancelBooking(booking);

            if (result <= 0)
                return BadRequest("Failed to cancel booking");

            return Ok("Booking cancelled successfully");
        }
    }
}