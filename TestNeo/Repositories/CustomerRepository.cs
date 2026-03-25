using System.Collections.Generic;
using System.Linq;
using ShopApp.Models;

namespace ShopApp.Repositories
{
    public class CustomerRepository
    {
        private readonly List<Customer> _customers = new List<Customer>();

        public List<Customer> GetAll()
        {
            return _customers;
        }

        public Customer? GetById(int id)
        {
            return _customers.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Customer customer)
        {
            _customers.Add(customer);
        }
    }
}