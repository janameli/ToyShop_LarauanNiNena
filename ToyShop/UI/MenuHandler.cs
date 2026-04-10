using System;
using System.Collections.Generic;
using ToyShop.Models;
using ToyShop.Services;

namespace ToyShop.UI
{
    public class MenuHandler
    {
        private InventoryService service;
        private User currentUser;

        public MenuHandler(InventoryService service)
        {
            this.service = service;
        }

        // ════════════════════════════════════════════════════════════════════
        //  RUN
        // ════════════════════════════════════════════════════════════════════

        public void Run()
        {
            ShowWelcomeBanner();

            if (!DoLogin())
            {
                Console.WriteLine("\n  Too many failed attempts. Exiting...");
                ConsoleHelper.Pause();
                return;
            }

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CategoryMenu();  break;
                    case "2": SupplierMenu();  break;
                    case "3": ProductMenu();   break;
                    case "4": StockMenu();     break;
                    case "5": ReportMenu();    break;
                    case "0": running = false; break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice. Please try again.");
                        ConsoleHelper.Pause();
                        break;
                }
            }

            Console.Clear();
            ConsoleHelper.ShowSuccess("Salamat! Goodbye, " + currentUser.Username + "!");
            Console.WriteLine("  Laruan ni Nena - Toy Shop");
            ConsoleHelper.Pause();
        }

        // ════════════════════════════════════════════════════════════════════
        //  WELCOME & LOGIN
        // ════════════════════════════════════════════════════════════════════

        private void ShowWelcomeBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════╗");
            Console.WriteLine("  ║       LARUAN NI NENA - TOY SHOP          ║");
            Console.WriteLine("  ║     Inventory Management System          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private bool DoLogin()
        {
            int attempts = 0;
            while (attempts < 3)
            {
                ShowWelcomeBanner();
                Console.WriteLine("  Login  (Attempt " + (attempts + 1) + " of 3)\n");

                try
                {
                    Console.Write("  Username: ");
                    string username = Console.ReadLine();

                    Console.Write("  Password: ");
                    string password = ConsoleHelper.ReadMaskedPassword();

                    User found = service.Login(username, password);

                    if (found != null)
                    {
                        currentUser = found;
                        ConsoleHelper.ShowSuccess("Welcome, " + found.Username + "! (" + found.Role + ")");
                        ConsoleHelper.Pause();
                        return true;
                    }
                    else
                    {
                        ConsoleHelper.ShowError("Wrong username or password.");
                        ConsoleHelper.Pause();
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.ShowError(ex.Message);
                    ConsoleHelper.Pause();
                }

                attempts++;
            }

            return false;
        }

        // ════════════════════════════════════════════════════════════════════
        //  MAIN MENU
        // ════════════════════════════════════════════════════════════════════

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ╔══════════════════════════════════════════╗");
            Console.WriteLine("  ║       LARUAN NI NENA - MAIN MENU         ║");
            Console.WriteLine("  ╠══════════════════════════════════════════╣");
            Console.ResetColor();
            Console.WriteLine("  ║  [1] Category Management                 ║");
            Console.WriteLine("  ║  [2] Supplier Management                 ║");
            Console.WriteLine("  ║  [3] Product Management                  ║");
            Console.WriteLine("  ║  [4] Stock Management                    ║");
            Console.WriteLine("  ║  [5] Reports                             ║");
            Console.WriteLine("  ║  [0] Logout / Exit                       ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("  Logged in as: " + currentUser.Username + " (" + currentUser.Role + ")");
            Console.Write("\n  Enter choice: ");
        }

        // ════════════════════════════════════════════════════════════════════
        //  CATEGORY MENU
        // ════════════════════════════════════════════════════════════════════

        private void CategoryMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.PrintHeader("CATEGORY MANAGEMENT");
                Console.WriteLine("  [1] Add Category");
                Console.WriteLine("  [2] View All Categories");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.Write("\n  Enter choice: ");

                switch (Console.ReadLine())
                {
                    case "1": AddCategory();    break;
                    case "2":
                        ViewAllCategories();
                        ConsoleHelper.Pause();
                        break;
                    case "0": back = true;       break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void AddCategory()
        {
            ConsoleHelper.PrintHeader("ADD CATEGORY");
            try
            {
                Console.Write("  Category Name: ");
                string name = Console.ReadLine();

                Console.Write("  Description  : ");
                string desc = Console.ReadLine();

                service.AddCategory(name, desc);
                ConsoleHelper.ShowSuccess("Category added successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void ViewAllCategories()
        {
            ConsoleHelper.PrintHeader("ALL CATEGORIES");
            List<Category> list = service.GetAllCategories();
            if (list.Count == 0)
            {
                Console.WriteLine("  No categories found.");
                return;
            }
            ConsoleHelper.PrintDivider();
            foreach (Category c in list)
                c.Display();
            ConsoleHelper.PrintDivider();
        }

        // ════════════════════════════════════════════════════════════════════
        //  SUPPLIER MENU
        // ════════════════════════════════════════════════════════════════════

        private void SupplierMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.PrintHeader("SUPPLIER MANAGEMENT");
                Console.WriteLine("  [1] Add Supplier");
                Console.WriteLine("  [2] View All Suppliers");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.Write("\n  Enter choice: ");

                switch (Console.ReadLine())
                {
                    case "1": AddSupplier();   break;
                    case "2":
                        ViewAllSuppliers();
                        ConsoleHelper.Pause();
                        break;
                    case "0": back = true;      break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void AddSupplier()
        {
            ConsoleHelper.PrintHeader("ADD SUPPLIER");
            try
            {
                Console.Write("  Company Name   : ");
                string company = Console.ReadLine();

                Console.Write("  Contact Person : ");
                string contact = Console.ReadLine();

                Console.Write("  Phone Number   : ");
                string phone = Console.ReadLine();

                Console.Write("  Email Address  : ");
                string email = Console.ReadLine();

                service.AddSupplier(company, contact, phone, email);
                ConsoleHelper.ShowSuccess("Supplier added successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void ViewAllSuppliers()
        {
            ConsoleHelper.PrintHeader("ALL SUPPLIERS");
            List<Supplier> list = service.GetAllSuppliers();
            if (list.Count == 0)
            {
                Console.WriteLine("  No suppliers found.");
                return;
            }
            PrintSupplierTable(list);
        }

        private void PrintSupplierTable(List<Supplier> list)
        {
            string line = "  +" + new string('-', 4) + "+" + new string('-', 26) + "+" +
                          new string('-', 22) + "+" + new string('-', 15) + "+" + new string('-', 24) + "+";

            Console.WriteLine(line);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  | {0,-2} | {1,-24} | {2,-20} | {3,-13} | {4,-22} |",
                "ID", "Company Name", "Contact Person", "Phone", "Email");
            Console.ResetColor();
            Console.WriteLine(line);

            foreach (Supplier s in list)
            {
                Console.WriteLine("  | {0,-2} | {1,-24} | {2,-20} | {3,-13} | {4,-22} |",
                    s.Id,
                    Truncate(s.CompanyName, 24),
                    Truncate(s.ContactPerson, 20),
                    Truncate(s.Phone, 13),
                    Truncate(s.Email, 22));
            }

            Console.WriteLine(line);
            Console.WriteLine("  Total: " + list.Count + " supplier(s)");
        }

        // ════════════════════════════════════════════════════════════════════
        //  PRODUCT MENU
        // ════════════════════════════════════════════════════════════════════

        private void ProductMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.PrintHeader("PRODUCT MANAGEMENT");
                Console.WriteLine("  [1] Add Product");
                Console.WriteLine("  [2] View All Products");
                Console.WriteLine("  [3] Search Product");
                Console.WriteLine("  [4] Update Product");
                Console.WriteLine("  [5] Delete Product");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.Write("\n  Enter choice: ");

                switch (Console.ReadLine())
                {
                    case "1": AddProduct();    break;
                    case "2":
                        ViewAllProducts();
                        ConsoleHelper.Pause();
                        break;
                    case "3": SearchProduct(); break;
                    case "4": UpdateProduct(); break;
                    case "5": DeleteProduct(); break;
                    case "0": back = true;      break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void AddProduct()
        {
            ConsoleHelper.PrintHeader("ADD PRODUCT");
            try
            {
                // Show available categories and suppliers first
                ViewAllCategories();
                Console.Write("\n  Select Category ID: ");
                string catInput = Console.ReadLine();
                int catId;
                if (!int.TryParse(catInput, out catId))
                    throw new Exception("Category ID must be a number.");

                Console.WriteLine();
                ViewAllSuppliers();
                Console.Write("\n  Select Supplier ID: ");
                string supInput = Console.ReadLine();
                int supId;
                if (!int.TryParse(supInput, out supId))
                    throw new Exception("Supplier ID must be a number.");

                Console.WriteLine();
                Console.Write("  Product Name       : ");
                string name = Console.ReadLine();

                Console.Write("  Item Code          : ");
                string code = Console.ReadLine();

                Console.Write("  Price (PHP)        : ");
                string priceInput = Console.ReadLine();
                double price;
                if (!double.TryParse(priceInput, out price))
                    throw new Exception("Price must be a valid number.");

                Console.Write("  Initial Stock      : ");
                string stockInput = Console.ReadLine();
                int stock;
                if (!int.TryParse(stockInput, out stock))
                    throw new Exception("Stock must be a whole number.");

                Console.Write("  Min Stock Alert    : ");
                string minInput = Console.ReadLine();
                int minStock;
                if (!int.TryParse(minInput, out minStock))
                    throw new Exception("Minimum stock must be a whole number.");

                service.AddProduct(name, code, price, stock, catId, supId, minStock, currentUser.Username);
                ConsoleHelper.ShowSuccess("Product added successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void ViewAllProducts()
        {
            ConsoleHelper.PrintHeader("ALL PRODUCTS - LARUAN NI NENA");
            List<Product> list = service.GetAllProducts();
            if (list.Count == 0)
            {
                Console.WriteLine("  No products found.");
                return;
            }
            PrintProductTable(list);
        }

        private void PrintProductTable(List<Product> list)
        {
            string line = "  +" + new string('-', 4) + "+" + new string('-', 28) + "+" +
                          new string('-', 11) + "+" + new string('-', 12) + "+" +
                          new string('-', 7) + "+" + new string('-', 5) + "+" +
                          new string('-', 16) + "+" + new string('-', 10) + "+";

            Console.WriteLine(line);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  | {0,-2} | {1,-26} | {2,-9} | {3,-10} | {4,-5} | {5,-3} | {6,-14} | {7,-8} |",
                "ID", "Product Name", "Item Code", "Price", "Stock", "Min", "Category", "Status");
            Console.ResetColor();
            Console.WriteLine(line);

            foreach (Product p in list)
            {
                Category cat = service.FindCategoryById(p.CategoryId);
                string catName = cat != null ? cat.Name : "Unknown";
                string status = p.IsLowStock() ? "LOW STOCK" : "OK";

                if (p.IsLowStock())
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("  | {0,-2} | {1,-26} | {2,-9} | {3,-10} | {4,-5} | {5,-3} | {6,-14} | {7,-8} |",
                    p.Id,
                    Truncate(p.ProductName, 26),
                    p.ItemCode,
                    "PHP " + p.Price.ToString("N2"),
                    p.Stock,
                    p.MinStock,
                    Truncate(catName, 14),
                    status);

                Console.ResetColor();
            }

            Console.WriteLine(line);
            Console.WriteLine("  Total: " + list.Count + " product(s)");
        }

        private string Truncate(string text, int maxLen)
        {
            if (text.Length <= maxLen) return text;
            return text.Substring(0, maxLen - 2) + "..";
        }

        private void SearchProduct()
        {
            ConsoleHelper.PrintHeader("SEARCH PRODUCT");
            try
            {
                Console.Write("  Enter name or item code to search: ");
                string keyword = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(keyword))
                    throw new Exception("Search keyword cannot be blank.");

                List<Product> results = service.SearchProducts(keyword);

                Console.WriteLine("\n  Results for \"" + keyword + "\":");

                if (results.Count == 0)
                {
                    Console.WriteLine("  No products matched your search.");
                }
                else
                {
                    PrintProductTable(results);
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void UpdateProduct()
        {
            ConsoleHelper.PrintHeader("UPDATE PRODUCT");
            try
            {
                ViewAllProducts();

                Console.Write("\n  Enter Product ID to update: ");
                string idInput = Console.ReadLine();
                int productId;
                if (!int.TryParse(idInput, out productId))
                    throw new Exception("Product ID must be a number.");

                Product target = service.FindProductById(productId);
                if (target == null)
                    throw new Exception("Product ID " + productId + " not found.");

                Console.WriteLine("\n  Editing: " + target.ProductName);
                Console.WriteLine("  (Press ENTER to keep current value)\n");

                Console.Write("  Product Name [" + target.ProductName + "]: ");
                string newName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newName)) newName = target.ProductName;

                Console.Write("  Item Code    [" + target.ItemCode + "]: ");
                string newCode = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newCode)) newCode = target.ItemCode;

                Console.Write("  Price        [" + target.Price.ToString("N2") + "]: ");
                string priceInput = Console.ReadLine();
                double newPrice = target.Price;
                if (!string.IsNullOrWhiteSpace(priceInput))
                {
                    if (!double.TryParse(priceInput, out newPrice))
                        throw new Exception("Price must be a valid number.");
                }

                Console.Write("  Stock Qty    [" + target.Stock + "]: ");
                string stockInput = Console.ReadLine();
                int newStock = target.Stock;
                if (!string.IsNullOrWhiteSpace(stockInput))
                {
                    if (!int.TryParse(stockInput, out newStock))
                        throw new Exception("Stock must be a whole number.");
                    if (newStock < 0)
                        throw new Exception("Stock cannot be negative.");
                }

                ViewAllCategories();
                Console.Write("\n  Category ID  [" + target.CategoryId + "]: ");
                string catInput = Console.ReadLine();
                int newCatId = target.CategoryId;
                if (!string.IsNullOrWhiteSpace(catInput))
                {
                    if (!int.TryParse(catInput, out newCatId))
                        throw new Exception("Category ID must be a number.");
                }

                ViewAllSuppliers();
                Console.Write("\n  Supplier ID  [" + target.SupplierId + "]: ");
                string supInput = Console.ReadLine();
                int newSupId = target.SupplierId;
                if (!string.IsNullOrWhiteSpace(supInput))
                {
                    if (!int.TryParse(supInput, out newSupId))
                        throw new Exception("Supplier ID must be a number.");
                }

                Console.Write("  Min Stock    [" + target.MinStock + "]: ");
                string minInput = Console.ReadLine();
                int newMin = target.MinStock;
                if (!string.IsNullOrWhiteSpace(minInput))
                {
                    if (!int.TryParse(minInput, out newMin))
                        throw new Exception("Minimum stock must be a whole number.");
                }

                service.UpdateProduct(productId, newName, newCode, newPrice,
                                      newStock, newCatId, newSupId, newMin, currentUser.Username);

                ConsoleHelper.ShowSuccess("Product updated successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void DeleteProduct()
        {
            ConsoleHelper.PrintHeader("DELETE PRODUCT");
            try
            {
                ViewAllProducts();

                Console.Write("\n  Enter Product ID to delete: ");
                string idInput = Console.ReadLine();
                int productId;
                if (!int.TryParse(idInput, out productId))
                    throw new Exception("Product ID must be a number.");

                Product target = service.FindProductById(productId);
                if (target == null)
                    throw new Exception("Product ID " + productId + " not found.");

                Console.WriteLine("\n  You are about to delete: " + target.ProductName);
                Console.Write("  Type 'yes' to confirm: ");
                string confirm = Console.ReadLine();

                if (confirm != null && confirm.Trim().ToLower() == "yes")
                {
                    service.DeleteProduct(productId, currentUser.Username);
                    ConsoleHelper.ShowSuccess("Product deleted successfully!");
                }
                else
                {
                    Console.WriteLine("\n  Deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        // ════════════════════════════════════════════════════════════════════
        //  STOCK MENU
        // ════════════════════════════════════════════════════════════════════

        private void StockMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.PrintHeader("STOCK MANAGEMENT");
                Console.WriteLine("  [1] Restock Product (Add Stock)");
                Console.WriteLine("  [2] Deduct Stock (Sold / Damaged)");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.Write("\n  Enter choice: ");

                switch (Console.ReadLine())
                {
                    case "1": RestockProduct(); break;
                    case "2": DeductStock();    break;
                    case "0": back = true;       break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void RestockProduct()
        {
            ConsoleHelper.PrintHeader("RESTOCK PRODUCT");
            try
            {
                ViewAllProducts();

                Console.Write("\n  Enter Product ID to restock: ");
                string idInput = Console.ReadLine();
                int productId;
                if (!int.TryParse(idInput, out productId))
                    throw new Exception("Product ID must be a number.");

                Product target = service.FindProductById(productId);
                if (target == null)
                    throw new Exception("Product ID " + productId + " not found.");

                Console.WriteLine("  Product: " + target.ProductName + "  |  Current Stock: " + target.Stock);
                Console.Write("  Amount to add: ");
                string amountInput = Console.ReadLine();
                int amount;
                if (!int.TryParse(amountInput, out amount))
                    throw new Exception("Amount must be a whole number.");

                service.RestockProduct(productId, amount, currentUser.Username);
                ConsoleHelper.ShowSuccess("Restocked! New stock: " + service.FindProductById(productId).Stock);
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        private void DeductStock()
        {
            ConsoleHelper.PrintHeader("DEDUCT STOCK");
            try
            {
                ViewAllProducts();

                Console.Write("\n  Enter Product ID: ");
                string idInput = Console.ReadLine();
                int productId;
                if (!int.TryParse(idInput, out productId))
                    throw new Exception("Product ID must be a number.");

                Product target = service.FindProductById(productId);
                if (target == null)
                    throw new Exception("Product ID " + productId + " not found.");

                Console.WriteLine("  Product: " + target.ProductName + "  |  Current Stock: " + target.Stock);

                Console.Write("  Reason (Sold/Damaged/Other): ");
                string reason = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(reason)) reason = "Not specified";

                Console.Write("  Amount to deduct: ");
                string amountInput = Console.ReadLine();
                int amount;
                if (!int.TryParse(amountInput, out amount))
                    throw new Exception("Amount must be a whole number.");

                service.DeductStock(productId, amount, reason, currentUser.Username);

                Product updated = service.FindProductById(productId);
                ConsoleHelper.ShowSuccess("Stock deducted! New stock: " + updated.Stock);

                if (updated.IsLowStock())
                    ConsoleHelper.ShowWarning(updated.ProductName + " is now low on stock! (Stock: " + updated.Stock + ")");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        // ════════════════════════════════════════════════════════════════════
        //  REPORT MENU
        // ════════════════════════════════════════════════════════════════════

        private void ReportMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.PrintHeader("REPORTS");
                Console.WriteLine("  [1] Transaction History");
                Console.WriteLine("  [2] Low Stock Items");
                Console.WriteLine("  [3] Total Inventory Value");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.Write("\n  Enter choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ViewTransactionHistory();
                        ConsoleHelper.Pause();
                        break;
                    case "2":
                        ViewLowStockItems();
                        ConsoleHelper.Pause();
                        break;
                    case "3":
                        ViewTotalInventoryValue();
                        ConsoleHelper.Pause();
                        break;
                    case "0": back = true; break;
                    default:
                        ConsoleHelper.ShowError("Invalid choice.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void ViewTransactionHistory()
        {
            ConsoleHelper.PrintHeader("TRANSACTION HISTORY");
            List<TransactionRecord> list = service.GetAllTransactions();
            if (list.Count == 0)
            {
                Console.WriteLine("  No transactions recorded yet.");
                return;
            }
            Console.WriteLine("  Total Records: " + list.Count);
            ConsoleHelper.PrintDivider();
            foreach (TransactionRecord t in list)
            {
                t.Display();
                ConsoleHelper.PrintDivider();
            }
        }

        private void ViewLowStockItems()
        {
            ConsoleHelper.PrintHeader("LOW STOCK ITEMS");
            List<Product> lowList = service.GetLowStockProducts();

            if (lowList.Count == 0)
            {
                ConsoleHelper.ShowSuccess("All products have enough stock. Walang problema!");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  " + lowList.Count + " product(s) are low on stock:");
            Console.ResetColor();
            Console.WriteLine();
            PrintProductTable(lowList);
        }

        private void ViewTotalInventoryValue()
        {
            ConsoleHelper.PrintHeader("TOTAL INVENTORY VALUE");
            List<Product> list = service.GetAllProducts();

            if (list.Count == 0)
            {
                Console.WriteLine("  No products in inventory.");
                return;
            }

            Console.WriteLine(string.Format("  {0,-30} {1,8}  {2,12}", "Product Name", "Stock", "Value"));
            ConsoleHelper.PrintDivider();

            foreach (Product p in list)
            {
                Console.WriteLine(string.Format("  {0,-30} {1,8}  PHP {2,8:N2}",
                    p.ProductName, p.Stock, p.GetTotalValue()));
            }

            ConsoleHelper.PrintDivider();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(string.Format("  {0,-30} {1,8}  PHP {2,8:N2}",
                "GRAND TOTAL", "", service.GetTotalInventoryValue()));
            Console.ResetColor();
        }
    }
}
