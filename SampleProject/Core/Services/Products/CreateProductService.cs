using BusinessEntities;
using Common;
using Data.Repositories;

namespace Core.Services.Products
{
    [AutoRegister]
    public class CreateProductService : ICreateProductService
    {
        private readonly IProductRepository _productRepository;

        public CreateProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Product Create(string name, string description, decimal price)
        {
            var product = new Product();
            product.SetName(name);
            product.SetDescription(description);
            product.SetPrice(price);
            _productRepository.Save(product);
            return product;
        }
    }
}