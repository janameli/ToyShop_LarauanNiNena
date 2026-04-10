using System;

namespace ToyShop.Models
{
    public class User
    {
        private static int idCounter = 1;

        private int id;
        private string username;
        private string password;
        private string role;

        public User(string username, string password, string role)
        {
            this.id = idCounter++;
            this.Username = username;
            this.password = password;
            this.Role = role;
        }

        public int Id
        {
            get { return id; }
        }

        public string Username
        {
            get { return username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Username cannot be blank.");
                username = value.Trim();
            }
        }

        public string Role
        {
            get { return role; }
            set { role = value ?? "Staff"; }
        }

        public bool CheckPassword(string inputPassword)
        {
            return password == inputPassword;
        }

        public void Display()
        {
            Console.WriteLine("  [" + id + "] " + username + " | Role: " + role);
        }
    }
}
