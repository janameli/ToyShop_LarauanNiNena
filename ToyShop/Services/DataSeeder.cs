using ToyShop.Models;

namespace ToyShop.Services
{
    public class DataSeeder
    {
        public static void Seed(DataStore store)
        {
            // Users (Filipino names)
            store.Users.Add(new User("nena_reyes", "nena2024", "Admin"));
            store.Users.Add(new User("kuya_danilo", "danilo123", "Staff"));

            // Categories
            store.Categories.Add(new Category("Action Figures", "Superhero and character figures"));
            store.Categories.Add(new Category("Board Games", "Family and strategy board games"));
            store.Categories.Add(new Category("Stuffed Toys", "Soft and plush stuffed animals"));
            store.Categories.Add(new Category("Building Blocks", "Stackable and LEGO-type blocks"));
            store.Categories.Add(new Category("Outdoor Toys", "Balls, bikes, and playground toys"));

            // Suppliers (Filipino names and companies)
            store.Suppliers.Add(new Supplier("Batangas Toy Traders", "Rosario Villanueva", "09171234501", "rosario@bttraders.ph"));
            store.Suppliers.Add(new Supplier("Manila Fun Wholesale", "Eduardo Bautista", "09281234502", "edu@manilafun.ph"));
            store.Suppliers.Add(new Supplier("Cebu Kids Supply Co.", "Maricel Salazar", "09391234503", "maricel@cebukids.ph"));

            // Products (toy shop items)
            store.Products.Add(new Product("Voltes V Die-Cast Figure",    "TOY-001", 549.00, 20, 1, 1,  5));
            store.Products.Add(new Product("Darna Action Figure",          "TOY-002", 399.00,  3, 1, 1,  5));
            store.Products.Add(new Product("Snakes and Ladders Set",       "TOY-003", 189.00, 15, 2, 2,  5));
            store.Products.Add(new Product("Bahay-Bahayan Board Game",     "TOY-004", 650.00,  4, 2, 2,  5));
            store.Products.Add(new Product("Teddy Bear (Medium)",          "TOY-005", 299.00, 30, 3, 3, 10));
            store.Products.Add(new Product("Stuffed Bunny Pink",           "TOY-006", 249.00,  2, 3, 3, 10));
            store.Products.Add(new Product("Colorful Building Blocks 100", "TOY-007", 450.00, 12, 4, 2,  5));
            store.Products.Add(new Product("Jumbo Rubber Ball",            "TOY-008", 120.00, 25, 5, 1,  8));

            // Seed initial transactions
            foreach (Product p in store.Products)
            {
                store.Transactions.Add(new TransactionRecord(
                    "Added Product", p.Id, p.ProductName,
                    p.Stock, "nena_reyes", "Initial stock loaded"));
            }
        }
    }
}
