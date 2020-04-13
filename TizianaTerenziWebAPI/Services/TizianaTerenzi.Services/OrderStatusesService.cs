namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class OrderStatusesService : IOrderStatusesService
    {
        private readonly IMapper mapper;

        private readonly IRepository<OrderStatus> orderStatusesRepository;

        public OrderStatusesService(IRepository<OrderStatus> orderStatusesRepository, IMapper mapper)
        {
            this.mapper = mapper;
            this.orderStatusesRepository = orderStatusesRepository;
        }

        public bool Any()
        {
            return this.orderStatusesRepository
                .All()
                .Any();
        }

        public async Task<bool> CreateOrderStatusAsync(OrderStatusServiceModel orderStatusServiceModel)
        {

            OrderStatus orderStatus = new OrderStatus
            {
                Name = orderStatusServiceModel.Name
            };

            await this.orderStatusesRepository.AddAsync(orderStatus);
            int result = await this.orderStatusesRepository.SaveChangesAsync();

            return result > 0;
        }

        public async Task CreateOrderStatusesRangeAsync(IEnumerable<OrderStatusServiceModel> orderStatuses)
        {
            IEnumerable<OrderStatus> statuses = orderStatuses
               .Select(orderStatus => new OrderStatus()
               {
                   Name = orderStatus.Name
               });

            await this.orderStatusesRepository.AddRangeAsync(statuses);
            await this.orderStatusesRepository.SaveChangesAsync();
        }

        public OrderStatusServiceModel FindByNameAsync(string orderStatusName)
        {
            return this.orderStatusesRepository
                .All()
                .AsEnumerable()
                .Select(orderStatus => this.mapper.Map<OrderStatusServiceModel>(orderStatus))
                .SingleOrDefault(orderStatus => orderStatus.Name == orderStatusName);
        }

        public IQueryable<OrderStatus> GetAllOrderStatuses()
        {
            return this.orderStatusesRepository.All();
        }
    }
}
