namespace TizianaTerenzi.Services
{
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;

    public class ProductsNotesService : IProductsNotesService
    {
        private readonly IRepository<ProductsNotes> productsNotesRepository;

        public ProductsNotesService(IRepository<ProductsNotes> productsNotesRepository)
        {
            this.productsNotesRepository = productsNotesRepository;
        }

        public async Task DeleteProductNotesAsync(string productId)
        {
            var productNotes = this.productsNotesRepository
                .All()
                .Where(productNote => productNote.ProductId == productId)
                .ToList();

            if (productNotes.Any())
            {
                this.productsNotesRepository.DeleteRange(productNotes);
                await this.productsNotesRepository.SaveChangesAsync();
            }
        }
    }
}
