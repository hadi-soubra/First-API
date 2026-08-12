using First_API.Models;

namespace First_API.Data {
    public static class FakeWarehouseStore
    {
        public static List<Product> Products = new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop",
                SKU = "LAP-001",
                Description = "A powerful laptop",
                Price = 999.99m,
                QuantityInStock = 50,
                SupplierName = "TechCorp",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 1, 10),
                LastUpdatedAt = new DateTime(2025, 1, 10)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Mouse",
                SKU = "MOU-002",
                Description = "Wireless ergonomic mouse",
                Price = 29.99m,
                QuantityInStock = 200,
                SupplierName = "PeripheralCo",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 1, 12),
                LastUpdatedAt = new DateTime(2025, 1, 12)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Keyboard",
                SKU = "KEY-003",
                Description = "Mechanical gaming keyboard",
                Price = 79.99m,
                QuantityInStock = 120,
                SupplierName = "PeripheralCo",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 2, 1),
                LastUpdatedAt = new DateTime(2025, 2, 1)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Scanner",
                SKU = "SCA-004",
                Description = "Flatbed document scanner",
                Price = 149.99m,
                QuantityInStock = 30,
                SupplierName = "OfficeTech",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 2, 15),
                LastUpdatedAt = new DateTime(2025, 2, 15)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Printer",
                SKU = "PRI-005",
                Description = "Color laser printer",
                Price = 349.99m,
                QuantityInStock = 15,
                SupplierName = "OfficeTech",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 3, 5),
                LastUpdatedAt = new DateTime(2025, 3, 5)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Monitor",
                SKU = "MON-006",
                Description = "27 inch 4K display",
                Price = 449.99m,
                QuantityInStock = 40,
                SupplierName = "TechCorp",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 3, 20),
                LastUpdatedAt = new DateTime(2025, 3, 20)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Webcam",
                SKU = "WEB-007",
                Description = "1080p HD webcam with microphone",
                Price = 59.99m,
                QuantityInStock = 90,
                SupplierName = "PeripheralCo",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 4, 2),
                LastUpdatedAt = new DateTime(2025, 4, 2)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "USB Hub",
                SKU = "USB-008",
                Description = "7-port USB 3.0 hub",
                Price = 24.99m,
                QuantityInStock = 150,
                SupplierName = "TechCorp",
                ExpiryDate = null,
                IsArchived = true,
                CreatedAt = new DateTime(2025, 4, 10),
                LastUpdatedAt = new DateTime(2025, 5, 1)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Headset",
                SKU = "HEA-009",
                Description = "Noise-cancelling wireless headset",
                Price = 129.99m,
                QuantityInStock = 0,
                SupplierName = "AudioPlus",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 5, 15),
                LastUpdatedAt = new DateTime(2025, 5, 15)
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Desk Lamp",
                SKU = "LAM-010",
                Description = "LED adjustable desk lamp",
                Price = 39.99m,
                QuantityInStock = 75,
                SupplierName = "OfficeTech",
                ExpiryDate = null,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 6, 1),
                LastUpdatedAt = new DateTime(2025, 6, 1)
            }
        };
    }
}
