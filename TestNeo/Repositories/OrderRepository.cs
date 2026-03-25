using System.Collections.Generic;
using ShopApp.Models;

namespace ShopApp.Repositories
{
    public class OrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public List<Order> GetAll()
        {
            return _orders;
        }

        public void Add(Order order)
        {
            _orders.Add(order);
        }
    }
}