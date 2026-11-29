using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class ProductController
    {
        private readonly ProductRepository productRepository;

        public ProductController()
        {
            productRepository = new ProductRepository();
        }

        public string Add(ProductDetailsModel model)
        {
            if (model == null) throw new Exception("Missing parameter: model");
            return productRepository.AddProduct(model);
        }

        public string GetNextProductId() => productRepository.GetNextProductId();

        public void Update(ProductDetailsModel model)
        {
            if (model == null) throw new Exception("Missing parameter: model");
            productRepository.UpdateProduct(model);
        }

        public List<ProductDetailsModel> GetAllProducts() =>
            productRepository.GetAll().OrderBy(p => p.ProductName, StringComparer.CurrentCultureIgnoreCase).ToList();

        public List<ProductDetailsModel> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return productRepository.GetAll();
            return productRepository.SearchProducts(keyword);
        }
        public List<ProductDetailsModel> GetProductsOrderedByStock()
        {
            return productRepository.GetProductsOrderedByStock();
        }

        public int GetTotalInventory() => productRepository.GetTotalInventory();

        public List<ProductDetailsModel> GetLowStockProducts(int threshold = 10) => productRepository.GetLowStockProducts(threshold);
    }
}