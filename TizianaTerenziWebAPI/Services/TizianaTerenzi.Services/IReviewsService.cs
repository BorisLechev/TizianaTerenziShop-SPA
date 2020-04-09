namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IReviewsService
    {
        Task<ReviewServiceModel> CreateReviewAsync(string text, string creatorId, string productId);

        Task DeleteProductReviewsAsync(string productId);

        Task DeleteReviewAsync(string reviewId);

        IEnumerable<ReviewServiceModel> GetProductReviews(string productId);

        bool Exists(string reviewId);

        string FindReviewIssuerById(string reviewId);
    }
}
