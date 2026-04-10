# Laruan ni Nena – Toy Shop Inventory System
**Midterm Exam – C# Console Application**

---

## How to Run

### Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Steps
```bash
git clone https://github.com/janameli/ToyShop.git
cd ToyShop
dotnet run
```

### Demo Login Accounts
| Username     | Password   | Role  |
|--------------|------------|-------|
| nena_reyes   | nena2024   | Admin |
| kuya_danilo  | danilo123  | Staff |

---

## Project Structure

```
ToyShop/
├── Program.cs
├── ToyShop.csproj
├── README.md
├── Models/
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── Product.cs
│   ├── User.cs
│   └── TransactionRecord.cs
├── Services/
│   ├── DataStore.cs
│   ├── DataSeeder.cs
│   └── InventoryService.cs
└── UI/
    ├── ConsoleHelper.cs
    └── MenuHandler.cs
```

---

## Features

- Login with masked password (max 3 attempts)
- Category Management – Add, View
- Supplier Management – Add, View
- Product Management – Add, View, Search, Update, Delete
- Stock Management – Restock, Deduct (Sold/Damaged)
- Reports – Transaction History, Low Stock Items, Total Inventory Value

---

## OOP Concepts Used

| Concept | Where |
|---|---|
| Classes & Objects | All 5 model files + all service/UI files |
| Constructors | Each model has a constructor |
| Properties with get/set | All model fields |
| Encapsulation | Private fields, public properties |
| Access Modifiers | private, public, static |
| Methods | Display(), AddStock(), RemoveStock(), IsLowStock(), GetTotalValue(), CheckPassword(), Login(), etc. |
| Exception Handling | try-catch in every menu action |

---

## Pre-loaded Sample Data

**Categories:** Action Figures, Board Games, Stuffed Toys, Building Blocks, Outdoor Toys

**Suppliers:**
- Batangas Toy Traders – Rosario Villanueva
- Manila Fun Wholesale – Eduardo Bautista
- Cebu Kids Supply Co. – Maricel Salazar

**Products:** Voltes V Die-Cast, Darna Action Figure, Snakes and Ladders, Bahay-Bahayan Board Game, Teddy Bear, Stuffed Bunny, Building Blocks 100pcs, Jumbo Rubber Ball

---

## Author
**Jana Melissa V. Regondola**
Course: BS Information Technology
Section: 3A
