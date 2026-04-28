using BusinessEntities;
using Common;
using Data.Repositories;

namespace Core.Services.Products
{
    [AutoRegister]
    public class UpdateProductService : IUpdateProductService
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void Update(Product product, string name, string description, decimal price)
        {
            product.SetName(name);
            product.SetDescription(description);
            product.SetPrice(price);
            _productRepository.Save(product);
        }
    }
}