using System;

namespace ToyShop.Models
{
    public class Category
    {
        private static int idCounter = 1;

        private int id;
        private string name;
        private string description;

        public Category(string name, string description)
        {
            this.id = idCounter++;
            this.Name = name;
            this.Description = description;
        }

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Category name cannot be blank.");
                name = value.Trim();
            }
        }

        public string Description
        {
            get { return description; }
            set { description = value ?? ""; }
        }

        public void Display()
        {
            Console.WriteLine("  [" + id + "] " + name + " - " + description);
        }
    }
}
