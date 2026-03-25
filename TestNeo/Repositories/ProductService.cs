using System;
using System.Collections.Generic;
using ShopApp.Models;
using ShopApp.Repositories;

namespace ShopApp.Services
{
    public class ProductService
    {
        private readonly ProductRepository _productRepository;
        private int _nextId = 1;

        public ProductService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void AddProduct(string name, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Product name is required.");

            if (price < 0)
                throw new Exception("Price cannot be negative.");

            if (stock < 0)
                throw new Exception("Stock cannot be negative.");

            var product = new Product
            {
                Id = _nextId++,
                Name = name,
                Price = price,
                Stock = stock
            };

            _productRepository.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAll();
        }

        public Product? GetProductById(int id)
        {
            return _productRepository.GetById(id);
        }
    }
}