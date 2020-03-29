namespace TizianaTerenzi.Services
{
    using System.Threading.Tasks;

    public interface IProductsNotesService
    {
        Task DeleteProductNotesAsync(string productId);
    }
}
