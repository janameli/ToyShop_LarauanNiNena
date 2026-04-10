using ToyShop.Services;
using ToyShop.UI;

namespace ToyShop
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.Title = "Laruan ni Nena - Toy Shop Inventory System";

            DataStore store = new DataStore();
            DataSeeder.Seed(store);

            InventoryService service = new InventoryService(store);
            MenuHandler menu = new MenuHandler(service);

            menu.Run();
        }
    }
}
