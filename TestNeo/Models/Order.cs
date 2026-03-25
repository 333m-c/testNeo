using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal GetGrandTotal()
        {
            return Items.Sum(x => x.GetTotal());
        }

        public override string ToString()
        {
            return $"Order #{Id} | Customer: {CustomerName} | Total: {GetGrandTotal()} | {CreatedAt}";
        }
    }
}