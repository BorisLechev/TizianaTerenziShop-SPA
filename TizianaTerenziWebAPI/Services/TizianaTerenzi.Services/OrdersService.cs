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
                .AsNoTracking()
                .First(o => o.Id == order.Id);

            return this.mapper.Map<OrderServiceModel>(createdOrder);
        }

        public async Task ApproveOrderAsync(string orderId)
        {
            var order = await this.ordersRepository
                .All()
                .SingleAsync(or => or.Id == orderId);

            order.StatusId = this.orderStatusesService.FindByNameAsync("Completed").Id;
            await this.ordersRepository.SaveChangesAsync();
        }

        public async Task DeleteProductOrdersAsync(string productId)
        {
            var productOrders = this.orderProductsRepository
                .All()
                .AsNoTracking()
                .Where(product => product.ProductId == productId)
                .ToList();

            this.orderProductsRepository.DeleteRange(productOrders);
            await this.orderProductsRepository.SaveChangesAsync();
        }

        public bool Exists(string orderId)
        {
            return this.ordersRepository
               .All()
               .AsNoTracking()
               .Any(order => order.Id == orderId);
        }

        public IEnumerable<OrderServiceModel> GetUserOrders(string userId)
        {
            return this.ordersRepository
                .All()
                .Include(order => order.Issuer)
                .Include(order => order.Products)
                .ThenInclude(product => product.Product)
                .Include(order => order.Status)
                .Where(order => order.IssuerId == userId)
                .Select(order => this.mapper.Map<OrderServiceModel>(order))
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<OrderServiceModel> GetApprovedOrders()
        {
            return this.ordersRepository
                .All()
                .AsNoTracking()
                .Include(order => order.Issuer)
                .Include(order => order.Products)
                .ThenInclude(product => product.Product)
                .Include(order => order.Status)
                .Where(order => order.Status.Name == "Completed")
                .Select(order => this.mapper.Map<OrderServiceModel>(order))
                .ToList();
        }

        public IEnumerable<OrderServiceModel> GetPendingOrders()
        {
            return this.ordersRepository
                .All()
                .AsNoTracking()
                .Include(order => order.Issuer)
                .Include(order => order.Products)
                .ThenInclude(product => product.Product)
                .Include(order => order.Status)
                .Where(order => order.Status.Name == "Pending")
                .Select(order => this.mapper.Map<OrderServiceModel>(order))
                .ToList();
        }
    }
}
