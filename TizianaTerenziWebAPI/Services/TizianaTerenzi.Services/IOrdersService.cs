namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IOrdersService
    {
        Task<OrderServiceModel> CreateOrderAsync(string userId, IEnumerable<OrderProductServiceModel> orderProducts);

        Task ApproveOrderAsync(string orderId);

        Task DeleteProductOrdersAsync(string productId);

        IEnumerable<OrderServiceModel> GetUserOrders(string userId);

        IEnumerable<OrderServiceModel> GetApprovedOrders();

        IEnumerable<OrderServiceModel> GetPendingOrders();

        bool Exists(string orderId);
    }
}
