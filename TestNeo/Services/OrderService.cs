using System;
using ShopApp.Models;
using ShopApp.Repositories;

namespace ShopApp.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;
        private readonly CustomerRepository _customerRepository;
        private int _nextId = 1;

        public OrderService(
            OrderRepository orderRepository,
            ProductRepository productRepository,
            CustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
        }

        public void CreateOrder(int customerId, int productId, int quantity)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            var product = _productRepository.GetById(productId);
            if (product == null)
                throw new Exception("Product not found.");

            if (quantity <= 0)
                throw new Exception("Quantity must be greater than 0.");

            if (product.Stock < quantity)
                throw new Exception("Not enough stock.");

            product.Stock -= quantity;

            var order = new Order
            {
                Id = _nextId++,
                CustomerId = customer.Id,
                CustomerName = customer.Name
            };

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.Price
            });

            _orderRepository.Add(order);
        }

        public System.Collections.Generic.List<Order> GetAllOrders()
        {
            return _orderRepository.GetAll();
        }
    }
}