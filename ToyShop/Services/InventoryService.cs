using System;
using System.Collections.Generic;
using ToyShop.Models;

namespace ToyShop.Services
{
    public class InventoryService
    {
        private DataStore store;

        public InventoryService(DataStore store)
        {
            this.store = store;
        }

        // ── AUTH ─────────────────────────────────────────────────────────────

        public User Login(string username, string password)
        {
            foreach (User u in store.Users)
            {
                if (u.Username == username && u.CheckPassword(password))
                    return u;
            }
            return null;
        }

        // ── CATEGORIES ───────────────────────────────────────────────────────

        public void AddCategory(string name, string description)
        {
            foreach (Category c in store.Categories)
            {
                if (c.Name.ToLower() == name.Trim().ToLower())
                    throw new Exception("A category named '" + name + "' already exists.");
            }
            store.Categories.Add(new Category(name, description));
        }

        public List<Category> GetAllCategories()
        {
            return store.Categories;
        }

        public Category FindCategoryById(int id)
        {
            foreach (Category c in store.Categories)
            {
                if (c.Id == id) return c;
            }
            return null;
        }

        // ── SUPPLIERS ────────────────────────────────────────────────────────

        public void AddSupplier(string companyName, string contactPerson, string phone, string email)
        {
            foreach (Supplier s in store.Suppliers)
            {
                if (s.CompanyName.ToLower() == companyName.Trim().ToLower())
                    throw new Exception("A supplier named '" + companyName + "' already exists.");
            }
            store.Suppliers.Add(new Supplier(companyName, contactPerson, phone, email));
        }

        public List<Supplier> GetAllSuppliers()
        {
            return store.Suppliers;
        }

        public Supplier FindSupplierById(int id)
        {
            foreach (Supplier s in store.Suppliers)
            {
                if (s.Id == id) return s;
            }
            return null;
        }

        // ── PRODUCTS ─────────────────────────────────────────────────────────

        public void AddProduct(string productName, string itemCode, double price,
                               int stock, int categoryId, int supplierId,
                               int minStock, string performedBy)
        {
            if (FindCategoryById(categoryId) == null)
                throw new Exception("Category ID " + categoryId + " does not exist.");

            if (FindSupplierById(supplierId) == null)
                throw new Exception("Supplier ID " + supplierId + " does not exist.");

            foreach (Product existing in store.Products)
            {
                if (existing.ItemCode == itemCode.Trim().ToUpper())
                    throw new Exception("Item code '" + itemCode.ToUpper() + "' is already used.");
            }

            Product newProduct = new Product(productName, itemCode, price, stock, categoryId, supplierId, minStock);
            store.Products.Add(newProduct);
            LogTransaction("Added Product", newProduct.Id, newProduct.ProductName, stock, performedBy, "New product added");
        }

        public List<Product> GetAllProducts()
        {
            return store.Products;
        }

        public Product FindProductById(int id)
        {
            foreach (Product p in store.Products)
            {
                if (p.Id == id) return p;
            }
            return null;
        }

        public List<Product> SearchProducts(string keyword)
        {
            List<Product> results = new List<Product>();
            string kw = keyword.Trim().ToLower();
            foreach (Product p in store.Products)
            {
                if (p.ProductName.ToLower().Contains(kw) || p.ItemCode.ToLower().Contains(kw))
                    results.Add(p);
            }
            return results;
        }

        public void UpdateProduct(int id, string productName, string itemCode, double price,
                                  int stock, int categoryId, int supplierId, int minStock, string performedBy)
        {
            Product target = FindProductById(id);
            if (target == null)
                throw new Exception("Product ID " + id + " not found.");

            if (FindCategoryById(categoryId) == null)
                throw new Exception("Category ID " + categoryId + " does not exist.");

            if (FindSupplierById(supplierId) == null)
                throw new Exception("Supplier ID " + supplierId + " does not exist.");

            // Check duplicate item code (skip self)
            foreach (Product p in store.Products)
            {
                if (p.Id != id && p.ItemCode == itemCode.Trim().ToUpper())
                    throw new Exception("Item code '" + itemCode.ToUpper() + "' is already used by another product.");
            }

            int oldStock = target.Stock;
            target.ProductName = productName;
            target.ItemCode = itemCode;
            target.Price = price;
            target.Stock = stock;
            target.CategoryId = categoryId;
            target.SupplierId = supplierId;
            target.MinStock = minStock;

            string note = "Product details updated";
            if (oldStock != stock)
                note += " | Stock changed from " + oldStock + " to " + stock;

            LogTransaction("Updated Product", target.Id, target.ProductName, stock - oldStock, performedBy, note);
        }

        public void DeleteProduct(int id, string performedBy)
        {
            Product target = FindProductById(id);
            if (target == null)
                throw new Exception("Product ID " + id + " not found.");

            LogTransaction("Deleted Product", target.Id, target.ProductName, 0, performedBy, "Product removed");
            store.Products.Remove(target);
            RenumberProducts();
        }

        private void RenumberProducts()
        {
            int counter = 1;
            foreach (Product p in store.Products)
            {
                p.SetId(counter);
                counter++;
            }
            Product.ResetCounter(counter);
        }

        // ── STOCK ────────────────────────────────────────────────────────────

        public void RestockProduct(int id, int amount, string performedBy)
        {
            Product target = FindProductById(id);
            if (target == null)
                throw new Exception("Product ID " + id + " not found.");

            target.AddStock(amount);
            LogTransaction("Restocked", target.Id, target.ProductName, amount, performedBy, "Stock replenished");
        }

        public void DeductStock(int id, int amount, string reason, string performedBy)
        {
            Product target = FindProductById(id);
            if (target == null)
                throw new Exception("Product ID " + id + " not found.");

            target.RemoveStock(amount);
            LogTransaction("Deducted Stock", target.Id, target.ProductName, -amount, performedBy, reason);
        }

        // ── REPORTS ──────────────────────────────────────────────────────────

        public List<TransactionRecord> GetAllTransactions()
        {
            return store.Transactions;
        }

        public List<Product> GetLowStockProducts()
        {
            List<Product> result = new List<Product>();
            foreach (Product p in store.Products)
            {
                if (p.IsLowStock()) result.Add(p);
            }
            return result;
        }

        public double GetTotalInventoryValue()
        {
            double total = 0;
            foreach (Product p in store.Products)
                total += p.GetTotalValue();
            return total;
        }

        // ── PRIVATE ──────────────────────────────────────────────────────────

        private void LogTransaction(string action, int productId, string productName,
                                     int quantity, string handledBy, string remarks)
        {
            store.Transactions.Add(new TransactionRecord(action, productId, productName,
                quantity, handledBy, remarks));
        }
    }
}
