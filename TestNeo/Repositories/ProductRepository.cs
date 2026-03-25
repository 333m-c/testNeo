using System.Collections.Generic;
using System.Linq;
using ShopApp.Models;

namespace ShopApp.Repositories
{
    public class ProductRepository
    {
        private readonly List<Product> _products = new List<Product>();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Product product)
        {
            _products.Add(product);
        }

        public bool Delete(int id)
        {
            var product = GetById(id);
            if (product == null) return false;

            _products.Remove(product);
            return true;
        }
    }
}