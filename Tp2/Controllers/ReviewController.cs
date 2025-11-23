using Microsoft.AspNetCore.Mvc;
using Tp2.Models;
using Tp2.Models.Repositories;

namespace Tp2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : Controller
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewController(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        [HttpPost]
        public IActionResult CreateReview([FromBody] Review review)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            review.CreatedAt = DateTime.Now;
            _reviewRepository.Add(review);

            return Ok(new { success = true, message = "Avis publié avec succès !" });
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetProductReviews(int productId)
        {
            var reviews = _reviewRepository.GetReviewsByProductId(productId);
            var avgRating = _reviewRepository.GetAverageRating(productId);
            var count = _reviewRepository.GetReviewCount(productId);

            return Ok(new
            {
                reviews = reviews,
                averageRating = avgRating,
                totalReviews = count
            });
        }
    }
}
