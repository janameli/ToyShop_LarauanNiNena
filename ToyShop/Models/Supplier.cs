using System;

namespace ToyShop.Models
{
    public class Supplier
    {
        private static int idCounter = 1;

        private int id;
        private string companyName;
        private string contactPerson;
        private string phone;
        private string email;

        public Supplier(string companyName, string contactPerson, string phone, string email)
        {
            this.id = idCounter++;
            this.CompanyName = companyName;
            this.ContactPerson = contactPerson;
            this.Phone = phone;
            this.Email = email;
        }

        public int Id
        {
            get { return id; }
        }

        public string CompanyName
        {
            get { return companyName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Company name cannot be blank.");
                companyName = value.Trim();
            }
        }

        public string ContactPerson
        {
            get { return contactPerson; }
            set { contactPerson = value ?? ""; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value ?? ""; }
        }

        public string Email
        {
            get { return email; }
            set { email = value ?? ""; }
        }

        public void Display()
        {
            Console.WriteLine("  [" + id + "] " + companyName);
            Console.WriteLine("       Contact: " + contactPerson + " | Phone: " + phone + " | Email: " + email);
        }
    }
}
