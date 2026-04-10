using System.Collections.Generic;
using ToyShop.Models;

namespace ToyShop.Services
{
    public class DataStore
    {
        public List<Category> Categories = new List<Category>();
        public List<Supplier> Suppliers = new List<Supplier>();
        public List<Product> Products = new List<Product>();
        public List<User> Users = new List<User>();
        public List<TransactionRecord> Transactions = new List<TransactionRecord>();
    }
}
