namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;

    public interface IReviewsService
    {
        Task<Review> CreateReviewAsync(string text, string creatorId, string productId);

        IQueryable<Review> GetProductReviews(string productId);
    }
}
