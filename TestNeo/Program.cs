using System;
using ShopApp.Repositories;
using ShopApp.Services;
using ShopApp.Utilities;

namespace ShopApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var productRepository = new ProductRepository();
            var customerRepository = new CustomerRepository();
            var orderRepository = new OrderRepository();

            var productService = new ProductService(productRepository);
            var customerService = new CustomerService(customerRepository);
            var orderService = new OrderService(orderRepository, productRepository, customerRepository);

            while (true)
            {
                Console.WriteLine("\n=== Shop Management System ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Show Products");
                Console.WriteLine("3. Add Customer");
                Console.WriteLine("4. Show Customers");
                Console.WriteLine("5. Create Order");
                Console.WriteLine("6. Show Orders");
                Console.WriteLine("0. Exit");

                int choice = InputHelper.ReadInt("Choose: ");

                try
                {
                    switch (choice)
                    {
                        case 1:
                            {
                                string name = InputHelper.ReadString("Product name: ");
                                decimal price = InputHelper.ReadDecimal("Price: ");
                                int stock = InputHelper.ReadInt("Stock: ");
                                productService.AddProduct(name, price, stock);
                                Console.WriteLine("Product added.");
                                break;
                            }
                        case 2:
                            {
                                var products = productService.GetAllProducts();
                                foreach (var p in products)
                                    Console.WriteLine(p);
                                break;
                            }
                        case 3:
                            {
                                string name = InputHelper.ReadString("Customer name: ");
                                string email = InputHelper.ReadString("Email: ");
                                customerService.AddCustomer(name, email);
                                Console.WriteLine("Customer added.");
                                break;
                            }
                        case 4:
                            {
                                var customers = customerService.GetAllCustomers();
                                foreach (var c in customers)
                                    Console.WriteLine(c);
                                break;
                            }
                        case 5:
                            {
                                int customerId = InputHelper.ReadInt("Customer ID: ");
                                int productId = InputHelper.ReadInt("Product ID: ");
                                int quantity = InputHelper.ReadInt("Quantity: ");

                                orderService.CreateOrder(customerId, productId, quantity);
                                Console.WriteLine("Order created.");
                                break;
                            }
                        case 6:
                            {
                                var orders = orderService.GetAllOrders();
                                foreach (var order in orders)
                                {
                                    Console.WriteLine(order);
                                    foreach (var item in order.Items)
                                    {
                                        Console.WriteLine($"   - {item.ProductName} x {item.Quantity} = {item.GetTotal()}");
                                    }
                                }
                                break;
                            }
                        case 0:
                            return;
                        default:
                            Console.WriteLine("Invalid menu.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}