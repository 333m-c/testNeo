using System;
using System.Collections.Generic;
using ShopApp.Models;
using ShopApp.Repositories;

namespace ShopApp.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;
        private int _nextId = 1;

        public CustomerService(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public void AddCustomer(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Customer name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required.");

            var customer = new Customer
            {
                Id = _nextId++,
                Name = name,
                Email = email
            };

            _customerRepository.Add(customer);
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll();
        }

        public Customer? GetCustomerById(int id)
        {
            return _customerRepository.GetById(id);
        }
    }
}