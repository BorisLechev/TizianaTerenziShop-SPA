namespace TizianaTerenzi.Services
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;

    public class ReviewsService : IReviewsService
    {
        private readonly IRepository<Review> reviewsRepository;

        public ReviewsService(IRepository<Review> reviewsRepository)
        {
            this.reviewsRepository = reviewsRepository;
        }

        public async Task<Review> CreateReviewAsync(string text, string creatorId, string productId)
        {
            var review = new Review()
            {
                Text = text,
                IssuerId = creatorId,
                ProductId = productId,
                LastModified = DateTime.UtcNow
            };

            await this.reviewsRepository.AddAsync(review);
            await this.reviewsRepository.SaveChangesAsync();

            return review;
        }

        public IQueryable<Review> GetProductReviews(string productId)
        {
            return this.reviewsRepository
             .All()
             //.Include(r => r.Creator)
             .Where(r => r.ProductId == productId);
        }
    }
}
