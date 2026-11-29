using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class OrderProductController
    {
        private readonly ProductOrderRepository _repository;
        private readonly string _cashier;

        public OrderProductController(string cashierUsername)
        {
            if (string.IsNullOrWhiteSpace(cashierUsername))
                throw new ArgumentException("A cashier must be logged in to use the cart.", nameof(cashierUsername));
            _repository = new ProductOrderRepository();
            _cashier = cashierUsername;
        }

        public void AddOrder(OrderProductModel order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.ProductId))
                return;

            _repository.AddOrUpdate(order, _cashier);
        }

        public List<OrderProductModel> GetOrders()
        {
            return _repository.GetAll(_cashier);
        }

        public void RemoveOrder(string productId)
        {
            if (!string.IsNullOrWhiteSpace(productId))
                _repository.Delete(productId, _cashier);
        }

        public void SetDiscount(string productId, decimal discountPercent)
        {
            if (string.IsNullOrWhiteSpace(productId)) throw new Exception("Please select an item.");
            if (discountPercent < 0 || discountPercent > 100) throw new Exception("Discount must be between 0% and 100%.");
            _repository.SetDiscount(productId, discountPercent, _cashier);
        }

        public void ClearAllOrders()
        {
            _repository.ClearAll(_cashier);
        }
    }
}
