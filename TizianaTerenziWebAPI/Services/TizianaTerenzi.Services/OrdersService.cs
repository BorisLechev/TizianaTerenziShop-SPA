using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TizianaTerenzi.Data.Common;
using TizianaTerenzi.Data.Models;
using TizianaTerenzi.Services.Models;

namespace TizianaTerenzi.Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrderStatusesService orderStatusesService;

        private readonly IRepository<Order> ordersRepository;

        private readonly IRepository<OrderProduct> orderProductsRepository;

        private readonly IMapper mapper;

        public OrdersService(
            IRepository<Order> ordersRepository,
            IRepository<OrderProduct> orderProductsRepository,
            IMapper mapper, IOrderStatusesService orderStatusesService)
        {
            this.ordersRepository = ordersRepository;
            this.orderProductsRepository = orderProductsRepository;
            this.mapper = mapper;
            this.orderStatusesService = orderStatusesService;
        }

        //public async Task CreateOrderAsync(string userId, IEnumerable<OrderProductServiceModel> orderProducts)
        public async Task<OrderServiceModel> CreateOrderAsync(string userId, IEnumerable<OrderProductServiceModel> orderProducts)
        {
            var order = new Order
            {
                IssuerId = userId,
                IssuedOn = DateTime.UtcNow,
                StatusId = this.orderStatusesService.FindByNameAsync("Pending").Id,
                Products = orderProducts
                .Select(orderProduct => this.mapper.Map<OrderProduct>(orderProduct))
                .ToList()
            };

            await this.ordersRepository.AddAsync(order);
            await this.ordersRepository.SaveChangesAsync();

            var createdOrder = this.ordersRepository
                .All()
                .Include(order => order.Products)
                .ThenInclude(product => product.Product)
                .First(o => o.Id == order.Id);

            return this.mapper.Map<OrderServiceModel>(createdOrder);
        }

        public async Task DeleteProductOrdersAsync(string productId)
        {
            var productOrders = this.orderProductsRepository
                .All()
                .Where(product => product.ProductId == productId)
                .ToList();

            this.orderProductsRepository.DeleteRange(productOrders);
            await this.orderProductsRepository.SaveChangesAsync();
        }

        public bool Exists(string orderId)
        {
            return this.ordersRepository
               .All()
               .Any(order => order.Id == orderId);
        }

        public IEnumerable<OrderServiceModel> GetUserOrders(string userId)
        {
            return this.ordersRepository
                .All()
                .Include(order => order.Issuer)
                .Include(order => order.Products)
                .ThenInclude(product => product.Product)
                .Where(order => order.IssuerId == userId)
                .Select(order => this.mapper.Map<OrderServiceModel>(order))
                .ToList();
        }
    }
}
