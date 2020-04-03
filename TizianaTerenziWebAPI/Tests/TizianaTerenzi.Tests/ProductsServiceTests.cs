namespace TizianaTerenzi.Tests
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services;
    using Xunit;

    public class ProductsServiceTests
    {
        private readonly IRepository<Product> productsRepository;

        private readonly ProductsService productsService;

        private readonly ProductTypesService productTypesService;

        private readonly FragranceGroupsService fragranceGroupsService;

        public ProductsServiceTests()
        {
            var options = new DbContextOptionsBuilder<TizianaTerenziDbContext>()
               .UseInMemoryDatabase(Guid.NewGuid().ToString())
               .Options;
            var dbContext = new TizianaTerenziDbContext(options);
            this.productsRepository = new EfRepository<Product>(dbContext);
            //this.productsService = new ProductsService(productsRepository);
        }

        [Fact]
        public async Task AnyMethodShouldReturnTrue()
        {
            var product = new Product
            {
                Name = "Laudano Nero"
            };

            //await productsService.CreateProductAsync(product);

            Assert.True(productsService.Any());
        }

        [Fact]
        public void AnyMethodShouldReturnFalse()
        {
            Assert.False(productsService.Any());
        }

        [Fact]
        public async Task CreateAsyncMethodShouldCreateProductSuccessfully()
        {
            var maremma = new Product
            {
                Name = "Maremma",
                Description = "bla-bla-bla.",
                Price = 140.00M,
                //ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                //ProductGroupId = productGroupsService.FindByNameAsync("Oriental Spicy").Id,
                Picture = "https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px"
            };

            //await productsService.CreateProductAsync(maremma);

            Assert.Equal(1, productsRepository.All().Count());

            var product = productsRepository.All().First();
            Assert.Equal("Maremma", product.Name);
            Assert.Equal("bla-bla-bla.", product.Description);
            Assert.Equal(140.00M, product.Price);
            //Assert.Equal(1, product.ProductTypeId);
            //Assert.Equal(7, product.ProductGroupId);
            Assert.Equal("https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px", product.Picture);
        }

        [Fact]
        public async Task CreateRangeAsyncMethodShouldCreateProductsSuccessfully()
        {
            var products = new List<Product>();

            var vele = new Product
            {
                Name = "Vele",
                Description = "bla-bla-bla.",
                Price = 280.00M,
                ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                FragranceGroupId = fragranceGroupsService.FindByNameAsync("Oriental Spicy").Id,
                Picture = "https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px",
                YearOfManufacture = 2015
            };

            products.Add(vele);

            var maremma = new Product
            {
                Name = "Maremma",
                Description = "bla-bla-bla.",
                Price = 140.00M,
                ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                FragranceGroupId = fragranceGroupsService.FindByNameAsync("Oriental Spicy").Id,
                Picture = "https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px",
                YearOfManufacture = 2013
            };

            products.Add(maremma);

            //await productsService.CreateProductsRangeAsync(products);

            Assert.Equal(2, productsRepository.All().Count());

            var firstProduct = productsRepository.All().First();

            Assert.Equal("Vele", firstProduct.Name);
            Assert.Equal("bla-bla-bla.", firstProduct.Description);
            Assert.Equal(280.00M, firstProduct.Price);
            Assert.Equal(1, firstProduct.ProductTypeId);
            Assert.Equal(8, firstProduct.FragranceGroupId);
            Assert.Equal("https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px", firstProduct.Picture);
            Assert.Equal(2015, firstProduct.YearOfManufacture);

            var secondProduct = productsRepository.All().Last();

            Assert.Equal("Maremma", secondProduct.Name);
            Assert.Equal("bla-bla-bla.", secondProduct.Description);
            Assert.Equal(140.00M, secondProduct.Price);
            Assert.Equal(1, secondProduct.ProductTypeId);
            Assert.Equal(8, secondProduct.FragranceGroupId);
            Assert.Equal("https://images.harrods.com/product/tiziana-terenzi/ursa-major-perfume-extract_000000000005359086.jpg?dwn=500px:568px", secondProduct.Picture);
            Assert.Equal(2013, secondProduct.YearOfManufacture);
        }
    }
}
