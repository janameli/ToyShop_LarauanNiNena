using System;

namespace ToyShop.Models
{
    public class Product
    {
        private static int idCounter = 1;

        private int id;
        private string productName;
        private string itemCode;
        private double price;
        private int stock;
        private int minStock;

        public Product(string productName, string itemCode, double price,
                       int stock, int categoryId, int supplierId, int minStock)
        {
            this.id = idCounter++;
            this.ProductName = productName;
            this.ItemCode = itemCode;
            this.Price = price;
            this.Stock = stock;
            this.CategoryId = categoryId;
            this.SupplierId = supplierId;
            this.MinStock = minStock;
            this.DateAdded = DateTime.Now;
        }

        public int Id
        {
            get { return id; }
        }

        public string ProductName
        {
            get { return productName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Product name cannot be blank.");
                productName = value.Trim();
            }
        }

        public string ItemCode
        {
            get { return itemCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Item code cannot be blank.");
                itemCode = value.Trim().ToUpper();
            }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                    throw new Exception("Price cannot be negative.");
                price = value;
            }
        }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value < 0)
                    throw new Exception("Stock cannot be negative.");
                stock = value;
            }
        }

        public int MinStock
        {
            get { return minStock; }
            set
            {
                if (value < 0)
                    throw new Exception("Minimum stock cannot be negative.");
                minStock = value;
            }
        }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public DateTime DateAdded { get; private set; }

        public bool IsLowStock()
        {
            return stock <= minStock;
        }

        public double GetTotalValue()
        {
            return price * stock;
        }

        // Used by InventoryService to renumber products after a deletion
        public void SetId(int newId)
        {
            id = newId;
        }

        public static void ResetCounter(int value)
        {
            idCounter = value;
        }

        public void AddStock(int amount)
        {
            if (amount <= 0)
                throw new Exception("Amount to add must be greater than zero.");
            stock += amount;
        }

        public void RemoveStock(int amount)
        {
            if (amount <= 0)
                throw new Exception("Amount to remove must be greater than zero.");
            if (amount > stock)
                throw new Exception("Not enough stock. Current stock: " + stock);
            stock -= amount;
        }

        public void Display()
        {
            string lowTag = IsLowStock() ? " [!LOW STOCK!]" : "";
            Console.WriteLine("  [" + id + "] " + productName + " (Code: " + itemCode + ")" + lowTag);
            Console.WriteLine("       Price: PHP " + price.ToString("N2") +
                              " | Stock: " + stock +
                              " | Min Stock: " + minStock);
        }
    }
}
