using System;

namespace ToyShop.Models
{
    public class TransactionRecord
    {
        private static int idCounter = 1;

        private int id;
        private string action;
        private int productId;
        private string productName;
        private int quantity;
        private string handledBy;
        private string remarks;
        private DateTime dateTime;

        public TransactionRecord(string action, int productId, string productName,
                                  int quantity, string handledBy, string remarks)
        {
            this.id = idCounter++;
            this.action = action;
            this.productId = productId;
            this.productName = productName;
            this.quantity = quantity;
            this.handledBy = handledBy;
            this.remarks = remarks;
            this.dateTime = DateTime.Now;
        }

        public int Id { get { return id; } }
        public string Action { get { return action; } }
        public int ProductId { get { return productId; } }
        public string ProductName { get { return productName; } }
        public int Quantity { get { return quantity; } }
        public string HandledBy { get { return handledBy; } }
        public string Remarks { get { return remarks; } }
        public DateTime DateTime { get { return dateTime; } }

        public void Display()
        {
            string qtyText = quantity == 0 ? "" : " | Qty: " + (quantity > 0 ? "+" : "") + quantity;
            Console.WriteLine("  #" + id + " [" + dateTime.ToString("MM/dd/yyyy hh:mm tt") + "]");
            Console.WriteLine("       Action: " + action + qtyText);
            Console.WriteLine("       Product: " + productName + " (ID " + productId + ")");
            Console.WriteLine("       By: " + handledBy + " | Remarks: " + remarks);
        }
    }
}
