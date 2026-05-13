using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly ReviewsBusiness _reviewsBusiness;

        public ReviewsController(ReviewsBusiness reviewsBusiness)
        {
            _reviewsBusiness = reviewsBusiness;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<ReviewDTO>> GetAllReviews()
        {
            var reviews = _reviewsBusiness.GetAllReviews();

            return Ok(reviews);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<ReviewDTO> GetReviewById(int id)
        {
            var review = _reviewsBusiness.GetReviewById(id);

            if (review == null)
                return NotFound("Review not found");

            return Ok(review);
        }

        // ================= ADD REVIEW =================
        [HttpPost]
        public ActionResult AddReview(ReviewDTO review)
        {
            int result = _reviewsBusiness.AddReview(review);

            if (result <= 0)
                return BadRequest("Invalid review data");

            return Ok(new
            {
                Message = "Review added successfully",
                ReviewId = result
            });
        }

        // ================= UPDATE REVIEW =================
        [HttpPut]
        public ActionResult UpdateReview(ReviewDTO review)
        {
            int result = _reviewsBusiness.UpdateReview(review);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok("Review updated successfully");
        }

        // ================= DELETE REVIEW =================
        [HttpDelete("{id}")]
        public ActionResult DeleteReview(int id)
        {
            int result = _reviewsBusiness.DeleteReview(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok("Review deleted successfully");
        }

        // ================= GET HOTEL AVERAGE RATING =================
        [HttpGet("AverageRating/{hotelId}")]
        public ActionResult GetHotelAverageRating(int hotelId)
        {
            var reviews = _reviewsBusiness.GetAllReviews();

            double average = _reviewsBusiness.GetHotelAverageRating(reviews, hotelId);

            return Ok(new
            {
                HotelId = hotelId,
                AverageRating = average
            });
        }
    }
}