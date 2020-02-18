using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TizianaTerenzi.Data;
using TizianaTerenzi.Data.Common;
using TizianaTerenzi.Data.Models;
using TizianaTerenzi.Services;
using TizianaTerenzi.Services.Models;
using Xunit;

namespace TizianaTerenzi.Tests
{
    public class ProductTypeServiceTests
    {
        private readonly IRepository<ProductType> productTypesRepository;

        private readonly ProductTypesService productTypeService;

        public ProductTypeServiceTests()
        {
            var options = new DbContextOptionsBuilder<TizianaTerenziDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TizianaTerenziDbContext(options);
            this.productTypesRepository = new EfRepository<ProductType>(dbContext);
            this.productTypeService = new ProductTypesService(this.productTypesRepository);
        }

        [Fact]
        public async Task AnyMethodShouldReturnTrue()
        {
            await this.productTypeService.CreateProductTypeAsync(new ProductTypeServiceModel
            {
                Name = "Fragrance"
            });

            Assert.True(this.productTypeService.Any());
        }

        [Fact]
        public void AnyMethod_ArrayShouldBeEmpty_ReturnFalse()
        {
            Assert.False(this.productTypeService.Any());
        }

        [Fact]
        public async Task CreateAsyncShouldCreateProductTypeSuccessfully()
        {
            await this.productTypeService.CreateProductTypeAsync(new ProductTypeServiceModel
            {
                Name = "Soap"
            });

            Assert.Equal(1, this.productTypesRepository.All().Count());
            Assert.Equal("Soap", this.productTypesRepository.All().First().Name);
        }

        [Fact]
        public async Task CreateRangeAsyncShouldCreateProductTypesSuccessfully()
        {
            await this.productTypeService.CreateProductTypesRangeAsync(new List<ProductTypeServiceModel>
            {
                new ProductTypeServiceModel { Name = "Shampoo" },
                new ProductTypeServiceModel { Name = "Body Wash" },
            });

            Assert.Equal(2, this.productTypesRepository.All().Count());
            Assert.Equal("Shampoo", this.productTypesRepository.All().First().Name);
            Assert.Equal("Body Wash", this.productTypesRepository.All().Last().Name);
        }
    }
}
