using System;
using System.Collections.Generic;
using BookingDataAccessLayer;

namespace BookingBusinessLayer
{
    public class ReviewsBusiness
    {
        private readonly ReviewsDataAccess _dataAccess;

        public ReviewsBusiness(ReviewsDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public List<ReviewDTO> GetAllReviews()
        {
            return _dataAccess.GetAllReviews();
        }

        public ReviewDTO GetReviewById(int id)
        {
            if (id <= 0)
                return null;

            return _dataAccess.GetReviewById(id);
        }

        public int AddReview(ReviewDTO review)
        {
            if (review == null)
                return -1;

            if (review.UserId <= 0 || review.HotelId <= 0)
                return -1;

            if (review.Rating < 1 || review.Rating > 5)
                return -1;

            if (string.IsNullOrWhiteSpace(review.Comment))
                return -1;

            review.CreatedAt = DateTime.Now;

            return _dataAccess.AddReview(review);
        }

        public int UpdateReview(ReviewDTO review)
        {
            if (review == null || review.ReviewId <= 0)
                return -1;

            if (review.Rating < 1 || review.Rating > 5)
                return -1;

            return _dataAccess.UpdateReview(review);
        }

        public int DeleteReview(int id)
        {
            if (id <= 0)
                return -1;

            return _dataAccess.DeleteReview(id);
        }

        public double GetHotelAverageRating(List<ReviewDTO> reviews, int hotelId)
        {
            if (reviews == null || reviews.Count == 0)
                return 0;

            double avg = 0;
            int count = 0;

            foreach (var r in reviews)
            {
                if (r.HotelId == hotelId)
                {
                    avg += r.Rating;
                    count++;
                }
            }

            return count == 0 ? 0 : avg / count;
        }
    }
}