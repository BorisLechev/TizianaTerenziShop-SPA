namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class ReviewsService : IReviewsService
    {
        private readonly IRepository<Review> reviewsRepository;

        private readonly IMapper mapper;

        public ReviewsService(IRepository<Review> reviewsRepository, IMapper mapper)
        { 
            this.reviewsRepository = reviewsRepository;
            this.mapper = mapper;
        }

        public async Task<ReviewServiceModel> CreateReviewAsync(string text, string creatorId, string productId)
        {
            var review = new Review()
            {
                ReviewText = text,
                IssuerId = creatorId,
                ProductId = productId,
                LastModified = DateTime.UtcNow
            };

            await this.reviewsRepository.AddAsync(review);
            await this.reviewsRepository.SaveChangesAsync();

            var reviewServiceModel = this.mapper.Map<ReviewServiceModel>(review);

            return reviewServiceModel;
        }

        public IEnumerable<ReviewServiceModel> GetProductReviews(string productId)
        {
            return this.reviewsRepository
            .All()
            .Include(r => r.Issuer)
            .Where(r => r.ProductId == productId)
            .Select(review => this.mapper.Map<ReviewServiceModel>(review))
            .AsNoTracking()
            .ToList();
        }

        public async Task DeleteProductReviewsAsync(string productId)
        {
            var reviews = this.reviewsRepository
                .All()
                .Where(product => product.ProductId == productId)
                .AsNoTracking()
                .ToList();

            this.reviewsRepository.DeleteRange(reviews);
            await this.reviewsRepository.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(string reviewId)
        {
            var review = new Review { Id = reviewId };

            this.reviewsRepository.Delete(review);
            await this.reviewsRepository.SaveChangesAsync();
        }

        public bool Exists(string reviewId)
        {
            return this.reviewsRepository
                .All()
                .AsNoTracking()
                .Any(review => review.Id == reviewId);
        }

        public string FindReviewIssuerById(string reviewId)
        {
            return this.reviewsRepository
                .All()
                .AsNoTracking()
                .Include(review => review.Issuer)
                .Single(review => review.Id == reviewId)
                .Issuer
                .UserName;
        }
    }
}
