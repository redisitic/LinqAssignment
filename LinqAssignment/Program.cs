using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqEFCoreAssignment
{
    // Models
    public class Shipment
    {
        public int ShipmentId { get; set; }
        public string ShipmentNumber { get; set; }
        public DateTime ShipmentDate { get; set; }
        public int OriginWarehouseId { get; set; }
        public int DestinationWarehouseId { get; set; }
        public List<Parcel> Parcels { get; set; }
    }

    public class Warehouse
    {
        public int WarehouseId { get; set; }
        public string Location { get; set; }
        public string ManagerName { get; set; }
    }

    public class Parcel
    {
        public int ParcelId { get; set; }
        public string ExternalParcelIdentifier { get; set; }
        public string ParcelTrackingNumber { get; set; }
        public string ParcelSSCCNumber { get; set; }
        public string ParcelTrackingURL { get; set; }
        public int ShipmentId { get; set; }
        public Shipment Shipment { get; set; }
        public List<OrderLine> OrderLines { get; set; }
    }

    public class OrderLine
    {
        public int Id { get; set; }
        public string OrderLineId { get; set; }
        public string CountryOfOrigin { get; set; }
        public string ItemDescription1 { get; set; }
        public string ItemDescription2 { get; set; }
        public string ProductNumber { get; set; }
        public int QuantityShipped { get; set; }
        public int? StatisticalNumber { get; set; }
        public double TotalVolume { get; set; }
        public string TotalVolumeUnitOfMeasure { get; set; }
        public double TotalWeight { get; set; }
        public string TotalWeightUnitOfMeasure { get; set; }
        public decimal TotalValue { get; set; }
        public string TotalValueCurrency { get; set; }
        public double UnitVolume { get; set; }
        public string UnitVolumeUnitOfMeasure { get; set; }
        public double UnitWeight { get; set; }
        public string UnitWeightUnitOfMeasure { get; set; }
        public decimal UnitValue { get; set; }
        public string UnitValueCurrency { get; set; }
        public string UnitMeasure { get; set; }
        public string Currency { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string HarmonizationCode { get; set; }
        public int OrderLineNumber { get; set; }
        public string OrderNumber { get; set; }
        public int PurchaseOrderLineNumber { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public double QuantityOrdered { get; set; }
        public string UnitOfMeasure { get; set; }
        public double Weight { get; set; }
        public double FreeFloat1 { get; set; }
        public double FreeFloat2 { get; set; }
        public double UnitPrice { get; set; }
        public double Volume { get; set; }
        public int ParcelIdFk { get; set; }
        public Parcel Parcel { get; set; }
    }

    // DbContext
    public class ShipmentContext : DbContext
    {
        private static string _connectionType = "";

        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Parcel> Parcels { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }

        public static void SetConnectionType(string type)
        {
            _connectionType = type;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            switch (_connectionType.ToLower())
            {
                case "sqlite":
                    optionsBuilder.UseSqlite("Data Source=ShipmentDB.db");
                    break;

                case "sqlserver":
                    optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=ShipmentDB;Trusted_Connection=True;TrustServerCertificate=True;");
                    break;

                default:
                    throw new InvalidOperationException("Database type not configured. Please select SQLite or SQL Server.");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderLine>()
                .HasKey(o => o.Id);

            modelBuilder.Entity<Parcel>()
                .HasOne(p => p.Shipment)
                .WithMany(s => s.Parcels)
                .HasForeignKey(p => p.ShipmentId);

            modelBuilder.Entity<OrderLine>()
                .HasOne(o => o.Parcel)
                .WithMany(p => p.OrderLines)
                .HasForeignKey(o => o.ParcelIdFk);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SelectDatabase();
            InitializeDatabase();

            bool exit = false;
            while (!exit)
            {
                DisplayMainMenu();
                Console.Write("\nEnter your choice (1-3): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    Console.Clear();
                    switch (choice)
                    {
                        case 1:
                            LinqQueriesMenu();
                            break;
                        case 2:
                            CrudOperationsMenu();
                            break;
                        case 3:
                            exit = true;
                            Console.WriteLine("Exiting application...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 3.");
                            break;
                    }

                    if (!exit && choice != 1 && choice != 2)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
            }
        }

        static void DisplayMainMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          LINQ & Entity Framework Core Assignment               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. LINQ Queries");
            Console.WriteLine("2. CRUD Operations");
            Console.WriteLine("3. Exit");
        }

        static void LinqQueriesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                DisplayLinqMenu();
                Console.Write("\nEnter your choice (1-10): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    Console.Clear();
                    switch (choice)
                    {
                        case 1: Question1(); break;
                        case 2: Question2(); break;
                        case 3: Question3(); break;
                        case 4: Question4(); break;
                        case 5: Question5(); break;
                        case 6: Question6(); break;
                        case 7: Question7(); break;
                        case 8: Question8(); break;
                        case 9: Question9(); break;
                        case 10: back = true; break;
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 10.");
                            break;
                    }

                    if (!back)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.ReadKey();
                }
            }
            Console.Clear();
        }

        static void DisplayLinqMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    LINQ QUERIES MENU                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1.  Filter shipments where OriginWarehouseId < 5");
            Console.WriteLine("2.  Order shipments by ShipmentDate (descending)");
            Console.WriteLine("3.  Find parcels with QuantityShipped > 100");
            Console.WriteLine("4.  Retrieve parcels with QuantityShipped > 50");
            Console.WriteLine("5.  Select third unique ProductNumber");
            Console.WriteLine("6.  Check if all order lines have quantities > 50");
            Console.WriteLine("7.  Combine shipments using Union");
            Console.WriteLine("8.  Join shipments with parcels (total quantity)");
            Console.WriteLine("9.  Aggregate total quantity across all order lines");
            Console.WriteLine("10. Back to Main Menu");
        }

        static void CrudOperationsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                DisplayCrudMenu();
                Console.Write("\nEnter your choice (1-9): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    Console.Clear();
                    switch (choice)
                    {
                        case 1: AddShipment(); break;
                        case 2: ViewAllShipments(); break;
                        case 3: UpdateShipment(); break;
                        case 4: DeleteShipment(); break;
                        case 5: AddParcel(); break;
                        case 6: ViewAllParcels(); break;
                        case 7: UpdateParcel(); break;
                        case 8: DeleteParcel(); break;
                        case 9: back = true; break;
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 9.");
                            break;
                    }

                    if (!back)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.ReadKey();
                }
            }
            Console.Clear();
        }

        static void DisplayCrudMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    CRUD OPERATIONS MENU                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("SHIPMENT OPERATIONS:");
            Console.WriteLine("1. Add New Shipment");
            Console.WriteLine("2. View All Shipments");
            Console.WriteLine("3. Update Shipment");
            Console.WriteLine("4. Delete Shipment");
            Console.WriteLine();
            Console.WriteLine("PARCEL OPERATIONS:");
            Console.WriteLine("5. Add New Parcel");
            Console.WriteLine("6. View All Parcels");
            Console.WriteLine("7. Update Parcel");
            Console.WriteLine("8. Delete Parcel");
            Console.WriteLine();
            Console.WriteLine("9. Back to Main Menu");
        }

        static void SelectDatabase()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          DATABASE CONFIGURATION                                ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Select the database type you want to use:");
            Console.WriteLine();
            Console.WriteLine("1. SQLite");
            Console.WriteLine();
            Console.WriteLine("2. SQL Server");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Enter your choice (1 or 2): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShipmentContext.SetConnectionType("sqlite");
                        Console.WriteLine("\nSQLite selected. DB File: 'ShipmentDB.db'");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                        return;

                    case "2":
                        ShipmentContext.SetConnectionType("sqlserver");
                        Console.WriteLine("\nSQL Server selected.");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                        break;
                }
            }
        }

        static void InitializeDatabase()
        {
            using (var context = new ShipmentContext())
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                if (!context.Warehouses.Any())
                {
                    context.Warehouses.AddRange(
                        new Warehouse { Location = "New York", ManagerName = "John Doe" },
                        new Warehouse { Location = "Los Angeles", ManagerName = "Jane Smith" },
                        new Warehouse { Location = "Chicago", ManagerName = "Robert Johnson" },
                        new Warehouse { Location = "Houston", ManagerName = "Maria Rodriguez" },
                        new Warehouse { Location = "Phoenix", ManagerName = "James Brown" }
                    );
                    context.SaveChanges();

                    var shipments = new List<Shipment>
                    {
                        new Shipment { ShipmentNumber = "SHP001", ShipmentDate = new DateTime(2024, 1, 1), OriginWarehouseId = 1, DestinationWarehouseId = 2 },
                        new Shipment { ShipmentNumber = "SHP002", ShipmentDate = new DateTime(2024, 2, 15), OriginWarehouseId = 2, DestinationWarehouseId = 3 },
                        new Shipment { ShipmentNumber = "SHP003", ShipmentDate = new DateTime(2024, 3, 10), OriginWarehouseId = 3, DestinationWarehouseId = 1 },
                        new Shipment { ShipmentNumber = "SHP004", ShipmentDate = new DateTime(2024, 4, 5), OriginWarehouseId = 4, DestinationWarehouseId = 5 },
                        new Shipment { ShipmentNumber = "SHP005", ShipmentDate = new DateTime(2024, 5, 20), OriginWarehouseId = 5, DestinationWarehouseId = 4 }
                    };
                    context.Shipments.AddRange(shipments);
                    context.SaveChanges();

                    var parcels = new List<Parcel>
                    {
                        new Parcel { ExternalParcelIdentifier = "EPID1", ParcelTrackingNumber = "PTN1", ParcelSSCCNumber = "PSSCN1", ParcelTrackingURL = "PTU1", ShipmentId = 1 },
                        new Parcel { ExternalParcelIdentifier = "EPID2", ParcelTrackingNumber = "PTN2", ParcelSSCCNumber = "PSSCN2", ParcelTrackingURL = "PTU2", ShipmentId = 2 },
                        new Parcel { ExternalParcelIdentifier = "EPID3", ParcelTrackingNumber = "PTN3", ParcelSSCCNumber = "PSSCN3", ParcelTrackingURL = "PTU3", ShipmentId = 3 },
                        new Parcel { ExternalParcelIdentifier = "EPID4", ParcelTrackingNumber = "PTN4", ParcelSSCCNumber = "PSSCN4", ParcelTrackingURL = "PTU4", ShipmentId = 4 },
                        new Parcel { ExternalParcelIdentifier = "EPID5", ParcelTrackingNumber = "PTN5", ParcelSSCCNumber = "PSSCN5", ParcelTrackingURL = "PTU5", ShipmentId = 5 }
                    };
                    context.Parcels.AddRange(parcels);
                    context.SaveChanges();

                    context.OrderLines.AddRange(
                        new OrderLine { OrderLineId = "OD1", CountryOfOrigin = "USA", ItemDescription1 = "Apple iPhone 13", ItemDescription2 = "256GB, Blue", ProductNumber = "PN1", QuantityShipped = 100, StatisticalNumber = 1, TotalVolume = 0.138, TotalVolumeUnitOfMeasure = "cubic feet", TotalWeight = 0.34, TotalWeightUnitOfMeasure = "pounds", TotalValue = 699.00m, TotalValueCurrency = "USD", UnitVolume = 0.000138, UnitVolumeUnitOfMeasure = "cubic feet", UnitWeight = 0.00034, UnitWeightUnitOfMeasure = "pounds", UnitValue = 699.00m, UnitValueCurrency = "USD", UnitMeasure = "each", Currency = "USD", Description1 = "Apple iPhone 13", Description2 = "256GB, Blue", HarmonizationCode = "8517.12.00", OrderLineNumber = 1, OrderNumber = "ON1", PurchaseOrderLineNumber = 1, PurchaseOrderNumber = "PON1", QuantityOrdered = 100.0, UnitOfMeasure = "each", Weight = 0.34, FreeFloat1 = 0.0, FreeFloat2 = 0.0, UnitPrice = 699.00, Volume = 0.138, ParcelIdFk = 1 },
                        new OrderLine { OrderLineId = "OD2", CountryOfOrigin = "South Korea", ItemDescription1 = "Samsung Galaxy S22", ItemDescription2 = "256GB, Phantom Black", ProductNumber = "PN2", QuantityShipped = 200, StatisticalNumber = 2, TotalVolume = 0.144, TotalVolumeUnitOfMeasure = "cubic feet", TotalWeight = 0.383, TotalWeightUnitOfMeasure = "pounds", TotalValue = 799.99m, TotalValueCurrency = "USD", UnitVolume = 0.000144, UnitVolumeUnitOfMeasure = "cubic feet", UnitWeight = 0.000383, UnitWeightUnitOfMeasure = "pounds", UnitValue = 799.99m, UnitValueCurrency = "USD", UnitMeasure = "each", Currency = "USD", Description1 = "Samsung Galaxy S22", Description2 = "256GB, Phantom Black", HarmonizationCode = "8517.12.00", OrderLineNumber = 2, OrderNumber = "ON2", PurchaseOrderLineNumber = 2, PurchaseOrderNumber = "PON2", QuantityOrdered = 200.0, UnitOfMeasure = "each", Weight = 0.383, FreeFloat1 = 0.0, FreeFloat2 = 0.0, UnitPrice = 799.99, Volume = 0.144, ParcelIdFk = 2 },
                        new OrderLine { OrderLineId = "OD3", CountryOfOrigin = "China", ItemDescription1 = "Xiaomi Mi 11", ItemDescription2 = "256GB, Horizon Blue", ProductNumber = "PN3", QuantityShipped = 300, StatisticalNumber = 3, TotalVolume = 0.139, TotalVolumeUnitOfMeasure = "cubic feet", TotalWeight = 0.362, TotalWeightUnitOfMeasure = "pounds", TotalValue = 599.99m, TotalValueCurrency = "USD", UnitVolume = 0.000139, UnitVolumeUnitOfMeasure = "cubic feet", UnitWeight = 0.000362, UnitWeightUnitOfMeasure = "pounds", UnitValue = 599.99m, UnitValueCurrency = "USD", UnitMeasure = "each", Currency = "USD", Description1 = "Xiaomi Mi 11", Description2 = "256GB, Horizon Blue", HarmonizationCode = "8517.12.00", OrderLineNumber = 3, OrderNumber = "ON3", PurchaseOrderLineNumber = 3, PurchaseOrderNumber = "PON3", QuantityOrdered = 300.0, UnitOfMeasure = "each", Weight = 0.362, FreeFloat1 = 0.0, FreeFloat2 = 0.0, UnitPrice = 599.99, Volume = 0.139, ParcelIdFk = 3 },
                        new OrderLine { OrderLineId = "OD4", CountryOfOrigin = "USA", ItemDescription1 = "Google Pixel 6", ItemDescription2 = "128GB, Sorta Seafoam", ProductNumber = "PN4", QuantityShipped = 400, StatisticalNumber = 4, TotalVolume = 0.141, TotalVolumeUnitOfMeasure = "cubic feet", TotalWeight = 0.368, TotalWeightUnitOfMeasure = "pounds", TotalValue = 599.00m, TotalValueCurrency = "USD", UnitVolume = 0.000141, UnitVolumeUnitOfMeasure = "cubic feet", UnitWeight = 0.000368, UnitWeightUnitOfMeasure = "pounds", UnitValue = 599.00m, UnitValueCurrency = "USD", UnitMeasure = "each", Currency = "USD", Description1 = "Google Pixel 6", Description2 = "128GB, Sorta Seafoam", HarmonizationCode = "8517.12.00", OrderLineNumber = 4, OrderNumber = "ON4", PurchaseOrderLineNumber = 4, PurchaseOrderNumber = "PON4", QuantityOrdered = 400.0, UnitOfMeasure = "each", Weight = 0.368, FreeFloat1 = 0.0, FreeFloat2 = 0.0, UnitPrice = 599.00, Volume = 0.141, ParcelIdFk = 4 },
                        new OrderLine { OrderLineId = "OD5", CountryOfOrigin = "China", ItemDescription1 = "OnePlus 9 Pro", ItemDescription2 = "256GB, Morning Mist", ProductNumber = "PN5", QuantityShipped = 500, StatisticalNumber = 5, TotalVolume = 0.142, TotalVolumeUnitOfMeasure = "cubic feet", TotalWeight = 0.372, TotalWeightUnitOfMeasure = "pounds", TotalValue = 699.00m, TotalValueCurrency = "USD", UnitVolume = 0.000142, UnitVolumeUnitOfMeasure = "cubic feet", UnitWeight = 0.000372, UnitWeightUnitOfMeasure = "pounds", UnitValue = 699.00m, UnitValueCurrency = "USD", UnitMeasure = "each", Currency = "USD", Description1 = "OnePlus 9 Pro", Description2 = "256GB, Morning Mist", HarmonizationCode = "8517.12.00", OrderLineNumber = 5, OrderNumber = "ON5", PurchaseOrderLineNumber = 5, PurchaseOrderNumber = "PON5", QuantityOrdered = 500.0, UnitOfMeasure = "each", Weight = 0.372, FreeFloat1 = 0.0, FreeFloat2 = 0.0, UnitPrice = 699.00, Volume = 0.142, ParcelIdFk = 5 }
                    );
                    context.SaveChanges();
                }
            }
        }

        // CRUD OPERATIONS - SHIPMENTS

        static void AddShipment()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ADD NEW SHIPMENT                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            try
            {
                using (var context = new ShipmentContext())
                {
                    var shipment = new Shipment();

                    Console.Write("Enter Shipment Number: ");
                    shipment.ShipmentNumber = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(shipment.ShipmentNumber))
                    {
                        Console.WriteLine("Error: Shipment Number cannot be empty.");
                        return;
                    }

                    // Check for duplicate
                    if (context.Shipments.Any(s => s.ShipmentNumber == shipment.ShipmentNumber))
                    {
                        Console.WriteLine("Error: Shipment Number already exists.");
                        return;
                    }

                    Console.Write("Enter Shipment Date (yyyy-mm-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime shipmentDate))
                    {
                        Console.WriteLine("Error: Invalid date format.");
                        return;
                    }
                    shipment.ShipmentDate = shipmentDate;

                    // Display available warehouses
                    var warehouses = context.Warehouses.ToList();
                    Console.WriteLine("\nAvailable Warehouses:");
                    foreach (var wh in warehouses)
                    {
                        Console.WriteLine($"  {wh.WarehouseId}. {wh.Location}");
                    }

                    Console.Write("\nEnter Origin Warehouse ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int originId) || !context.Warehouses.Any(w => w.WarehouseId == originId))
                    {
                        Console.WriteLine("Error: Invalid Origin Warehouse ID.");
                        return;
                    }
                    shipment.OriginWarehouseId = originId;

                    Console.Write("Enter Destination Warehouse ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int destId) || !context.Warehouses.Any(w => w.WarehouseId == destId))
                    {
                        Console.WriteLine("Error: Invalid Destination Warehouse ID.");
                        return;
                    }
                    shipment.DestinationWarehouseId = destId;

                    context.Shipments.Add(shipment);
                    context.SaveChanges();

                    Console.WriteLine($"\nShipment '{shipment.ShipmentNumber}' added successfully! (ID: {shipment.ShipmentId})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding shipment: {ex.Message}");
            }
        }

        static void ViewAllShipments()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ALL SHIPMENTS                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            using (var context = new ShipmentContext())
            {
                var shipments = context.Shipments.Include(s => s.Parcels).ToList();

                if (!shipments.Any())
                {
                    Console.WriteLine("No shipments found.");
                    return;
                }

                Console.WriteLine("┌────┬─────────────────┬──────────────┬──────────┬──────────────┬────────────┐");
                Console.WriteLine("│ ID │ Shipment Number │ Date         │ Origin   │ Destination  │ Parcels    │");
                Console.WriteLine("├────┼─────────────────┼──────────────┼──────────┼──────────────┼────────────┤");

                foreach (var s in shipments)
                {
                    Console.WriteLine($"│ {s.ShipmentId,-2} │ {s.ShipmentNumber,-15} │ {s.ShipmentDate.ToShortDateString(),-12} │ {s.OriginWarehouseId,-8} │ {s.DestinationWarehouseId,-12} │ {s.Parcels?.Count ?? 0,-10} │");
                }

                Console.WriteLine("└────┴─────────────────┴──────────────┴──────────┴──────────────┴────────────┘");
            }
        }

        static void UpdateShipment()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    UPDATE SHIPMENT                             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            ViewAllShipments();

            Console.Write("\nEnter Shipment ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID.");
                return;
            }

            try
            {
                using (var context = new ShipmentContext())
                {
                    var shipment = context.Shipments.Find(id);
                    if (shipment == null)
                    {
                        Console.WriteLine("Error: Shipment not found.");
                        return;
                    }

                    Console.WriteLine($"\nCurrent values:");
                    Console.WriteLine($"  Shipment Number: {shipment.ShipmentNumber}");
                    Console.WriteLine($"  Date: {shipment.ShipmentDate.ToShortDateString()}");
                    Console.WriteLine($"  Origin Warehouse: {shipment.OriginWarehouseId}");
                    Console.WriteLine($"  Destination Warehouse: {shipment.DestinationWarehouseId}");

                    Console.Write("\nEnter new Shipment Number (or press Enter to skip): ");
                    string newNumber = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newNumber))
                    {
                        if (context.Shipments.Any(s => s.ShipmentNumber == newNumber && s.ShipmentId != id))
                        {
                            Console.WriteLine("Error: Shipment Number already exists.");
                            return;
                        }
                        shipment.ShipmentNumber = newNumber;
                    }

                    Console.Write("Enter new Shipment Date (yyyy-mm-dd) (or press Enter to skip): ");
                    string dateInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(dateInput) && DateTime.TryParse(dateInput, out DateTime newDate))
                    {
                        shipment.ShipmentDate = newDate;
                    }

                    var warehouses = context.Warehouses.ToList();
                    Console.WriteLine("\nAvailable Warehouses:");
                    foreach (var wh in warehouses)
                    {
                        Console.WriteLine($"  {wh.WarehouseId}. {wh.Location}");
                    }

                    Console.Write("\nEnter new Origin Warehouse ID (or press Enter to skip): ");
                    string originInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(originInput) && int.TryParse(originInput, out int newOrigin))
                    {
                        if (context.Warehouses.Any(w => w.WarehouseId == newOrigin))
                            shipment.OriginWarehouseId = newOrigin;
                        else
                            Console.WriteLine("Warning: Invalid Warehouse ID, skipping.");
                    }

                    Console.Write("Enter new Destination Warehouse ID (or press Enter to skip): ");
                    string destInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(destInput) && int.TryParse(destInput, out int newDest))
                    {
                        if (context.Warehouses.Any(w => w.WarehouseId == newDest))
                            shipment.DestinationWarehouseId = newDest;
                        else
                            Console.WriteLine("Warning: Invalid Warehouse ID, skipping.");
                    }

                    context.SaveChanges();
                    Console.WriteLine($"\nShipment '{shipment.ShipmentNumber}' updated successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating shipment: {ex.Message}");
            }
        }

        static void DeleteShipment()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    DELETE SHIPMENT                             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            ViewAllShipments();

            Console.Write("\nEnter Shipment ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID.");
                return;
            }

            try
            {
                using (var context = new ShipmentContext())
                {
                    var shipment = context.Shipments.Include(s => s.Parcels).FirstOrDefault(s => s.ShipmentId == id);
                    if (shipment == null)
                    {
                        Console.WriteLine("Error: Shipment not found.");
                        return;
                    }

                    if (shipment.Parcels != null && shipment.Parcels.Any())
                    {
                        Console.WriteLine($"Warning: This shipment has {shipment.Parcels.Count} parcel(s) associated with it.");
                        Console.Write("Delete anyway? (y/n): ");
                        if (Console.ReadLine()?.ToLower() != "y")
                        {
                            Console.WriteLine("Deletion cancelled.");
                            return;
                        }
                    }

                    Console.Write($"Are you sure you want to delete shipment '{shipment.ShipmentNumber}'? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        context.Shipments.Remove(shipment);
                        context.SaveChanges();
                        Console.WriteLine($"\nShipment '{shipment.ShipmentNumber}' deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Deletion cancelled.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting shipment: {ex.Message}");
            }
        }

        // CRUD OPERATIONS - PARCELS

        static void AddParcel()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ADD NEW PARCEL                              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            try
            {
                using (var context = new ShipmentContext())
                {
                    var shipments = context.Shipments.ToList();
                    if (!shipments.Any())
                    {
                        Console.WriteLine("Error: No shipments available. Please add a shipment first.");
                        return;
                    }

                    Console.WriteLine("Available Shipments:");
                    foreach (var s in shipments)
                    {
                        Console.WriteLine($"  {s.ShipmentId}. {s.ShipmentNumber} ({s.ShipmentDate.ToShortDateString()})");
                    }

                    Console.Write("\nEnter Shipment ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int shipmentId) || !context.Shipments.Any(s => s.ShipmentId == shipmentId))
                    {
                        Console.WriteLine("Error: Invalid Shipment ID.");
                        return;
                    }

                    var parcel = new Parcel { ShipmentId = shipmentId };

                    Console.Write("Enter External Parcel Identifier: ");
                    parcel.ExternalParcelIdentifier = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(parcel.ExternalParcelIdentifier))
                    {
                        Console.WriteLine("Error: External Parcel Identifier cannot be empty.");
                        return;
                    }

                    if (context.Parcels.Any(p => p.ExternalParcelIdentifier == parcel.ExternalParcelIdentifier))
                    {
                        Console.WriteLine("Error: External Parcel Identifier already exists.");
                        return;
                    }

                    Console.Write("Enter Parcel Tracking Number: ");
                    parcel.ParcelTrackingNumber = Console.ReadLine();

                    Console.Write("Enter Parcel SSCC Number: ");
                    parcel.ParcelSSCCNumber = Console.ReadLine();

                    Console.Write("Enter Parcel Tracking URL: ");
                    parcel.ParcelTrackingURL = Console.ReadLine();

                    context.Parcels.Add(parcel);
                    context.SaveChanges();

                    Console.WriteLine($"\nParcel '{parcel.ExternalParcelIdentifier}' added successfully! (ID: {parcel.ParcelId})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding parcel: {ex.Message}");
            }
        }

        static void ViewAllParcels()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ALL PARCELS                                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            using (var context = new ShipmentContext())
            {
                var parcels = context.Parcels.Include(p => p.Shipment).Include(p => p.OrderLines).ToList();

                if (!parcels.Any())
                {
                    Console.WriteLine("No parcels found.");
                    return;
                }

                Console.WriteLine("┌────┬──────────┬─────────────┬────────────┬─────────────────┬────────────┐");
                Console.WriteLine("│ ID │ Ext ID   │ Track Num   │ SSCC Num   │ Shipment        │ OrderLines │");
                Console.WriteLine("├────┼──────────┼─────────────┼────────────┼─────────────────┼────────────┤");

                foreach (var p in parcels)
                {
                    string shipNum = p.Shipment?.ShipmentNumber ?? "N/A";
                    Console.WriteLine($"│ {p.ParcelId,-2} │ {p.ExternalParcelIdentifier,-8} │ {p.ParcelTrackingNumber,-11} │ {p.ParcelSSCCNumber,-10} │ {shipNum,-15} │ {p.OrderLines?.Count ?? 0,-10} │");
                }

                Console.WriteLine("└────┴──────────┴─────────────┴────────────┴─────────────────┴────────────┘");
            }
        }

        static void UpdateParcel()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    UPDATE PARCEL                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            ViewAllParcels();

            Console.Write("\nEnter Parcel ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID.");
                return;
            }

            try
            {
                using (var context = new ShipmentContext())
                {
                    var parcel = context.Parcels.Find(id);
                    if (parcel == null)
                    {
                        Console.WriteLine("Error: Parcel not found.");
                        return;
                    }

                    Console.WriteLine($"\nCurrent values:");
                    Console.WriteLine($"  External ID: {parcel.ExternalParcelIdentifier}");
                    Console.WriteLine($"  Tracking Number: {parcel.ParcelTrackingNumber}");
                    Console.WriteLine($"  SSCC Number: {parcel.ParcelSSCCNumber}");
                    Console.WriteLine($"  Tracking URL: {parcel.ParcelTrackingURL}");

                    Console.Write("\nEnter new External Parcel Identifier (or press Enter to skip): ");
                    string newExtId = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newExtId))
                    {
                        if (context.Parcels.Any(p => p.ExternalParcelIdentifier == newExtId && p.ParcelId != id))
                        {
                            Console.WriteLine("Error: External Parcel Identifier already exists.");
                            return;
                        }
                        parcel.ExternalParcelIdentifier = newExtId;
                    }

                    Console.Write("Enter new Tracking Number (or press Enter to skip): ");
                    string newTracking = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTracking))
                        parcel.ParcelTrackingNumber = newTracking;

                    Console.Write("Enter new SSCC Number (or press Enter to skip): ");
                    string newSSCC = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newSSCC))
                        parcel.ParcelSSCCNumber = newSSCC;

                    Console.Write("Enter new Tracking URL (or press Enter to skip): ");
                    string newURL = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newURL))
                        parcel.ParcelTrackingURL = newURL;

                    context.SaveChanges();
                    Console.WriteLine($"\nParcel '{parcel.ExternalParcelIdentifier}' updated successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating parcel: {ex.Message}");
            }
        }

        static void DeleteParcel()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    DELETE PARCEL                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            ViewAllParcels();

            Console.Write("\nEnter Parcel ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID.");
                return;
            }

            try
            {
                using (var context = new ShipmentContext())
                {
                    var parcel = context.Parcels.Include(p => p.OrderLines).FirstOrDefault(p => p.ParcelId == id);
                    if (parcel == null)
                    {
                        Console.WriteLine("Error: Parcel not found.");
                        return;
                    }

                    if (parcel.OrderLines != null && parcel.OrderLines.Any())
                    {
                        Console.WriteLine($"Warning: This parcel has {parcel.OrderLines.Count} order line(s) associated with it.");
                        Console.Write("Delete anyway? (y/n): ");
                        if (Console.ReadLine()?.ToLower() != "y")
                        {
                            Console.WriteLine("Deletion cancelled.");
                            return;
                        }
                    }

                    Console.Write($"Are you sure you want to delete parcel '{parcel.ExternalParcelIdentifier}'? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        context.Parcels.Remove(parcel);
                        context.SaveChanges();
                        Console.WriteLine($"\nParcel '{parcel.ExternalParcelIdentifier}' deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Deletion cancelled.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting parcel: {ex.Message}");
            }
        }

        // LINQ QUERIES (FIXED FOR SQLITE)

        static void Question1()
        {
            Console.WriteLine("Question 1: Filter shipments where OriginWarehouseId < 5\n");

            using (var context = new ShipmentContext())
            {
                var result = context.Shipments
                    .Where(s => s.OriginWarehouseId < 5)
                    .Select(s => new { s.ShipmentNumber, s.ShipmentDate })
                    .ToList();

                Console.WriteLine("┌─────────────────┬──────────────────────┐");
                Console.WriteLine("│ ShipmentNumber  │ ShipmentDate         │");
                Console.WriteLine("├─────────────────┼──────────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ShipmentNumber,-15} │ {item.ShipmentDate.ToShortDateString(),-20} │");
                }
                Console.WriteLine("└─────────────────┴──────────────────────┘");
            }
        }

        static void Question2()
        {
            Console.WriteLine("Question 2: Order shipments by ShipmentDate (descending)\n");

            using (var context = new ShipmentContext())
            {
                var result = context.Shipments
                    .OrderByDescending(s => s.ShipmentDate)
                    .Select(s => new { s.ShipmentNumber, s.ShipmentDate })
                    .ToList();

                Console.WriteLine("┌─────────────────┬──────────────────────┐");
                Console.WriteLine("│ ShipmentNumber  │ ShipmentDate         │");
                Console.WriteLine("├─────────────────┼──────────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ShipmentNumber,-15} │ {item.ShipmentDate.ToShortDateString(),-20} │");
                }
                Console.WriteLine("└─────────────────┴──────────────────────┘");
            }
        }

        static void Question3()
        {
            Console.WriteLine("Question 3: Find parcels with QuantityShipped > 100\n");

            using (var context = new ShipmentContext())
            {
                // Load data into memory to avoid SQL translation issues
                var parcels = context.Parcels.ToList();
                var orderLines = context.OrderLines.Where(ol => ol.QuantityShipped > 100).ToList();

                var result = parcels
                    .Join(orderLines,
                          p => p.ParcelId,
                          ol => ol.ParcelIdFk,
                          (p, ol) => new { p.ExternalParcelIdentifier, ol.QuantityShipped })
                    .ToList();

                Console.WriteLine("┌──────────────────────────────┬──────────────────┐");
                Console.WriteLine("│ ExternalParcelIdentifier     │ QuantityShipped  │");
                Console.WriteLine("├──────────────────────────────┼──────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ExternalParcelIdentifier,-28} │ {item.QuantityShipped,-16} │");
                }
                Console.WriteLine("└──────────────────────────────┴──────────────────┘");
            }
        }

        static void Question4()
        {
            Console.WriteLine("Question 4: Retrieve parcels with QuantityShipped > 50\n");

            using (var context = new ShipmentContext())
            {
                var result = context.OrderLines
                    .Where(ol => ol.QuantityShipped > 50)
                    .Join(context.Parcels,
                          ol => ol.ParcelIdFk,
                          p => p.ParcelId,
                          (ol, p) => new { p.ExternalParcelIdentifier, ol.QuantityShipped })
                    .ToList();

                Console.WriteLine("┌──────────────────────────────┬──────────────────┐");
                Console.WriteLine("│ ExternalParcelIdentifier     │ QuantityShipped  │");
                Console.WriteLine("├──────────────────────────────┼──────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ExternalParcelIdentifier,-28} │ {item.QuantityShipped,-16} │");
                }
                Console.WriteLine("└──────────────────────────────┴──────────────────┘");
            }
        }

        static void Question5()
        {
            Console.WriteLine("Question 5: Select third unique ProductNumber\n");

            using (var context = new ShipmentContext())
            {
                var result = context.OrderLines
                    .Select(ol => ol.ProductNumber)
                    .Distinct()
                    .Skip(2)
                    .FirstOrDefault();

                Console.WriteLine("┌──────────────────────────────┐");
                Console.WriteLine("│ Third Unique ProductNumber   │");
                Console.WriteLine("├──────────────────────────────┤");
                Console.WriteLine($"│ {result ?? "N/A",-28} │");
                Console.WriteLine("└──────────────────────────────┘");
            }
        }

        static void Question6()
        {
            Console.WriteLine("Question 6: Check if all order lines in each parcel have quantities > 50\n");

            using (var context = new ShipmentContext())
            {
                var parcels = context.Parcels.ToList();
                var orderLines = context.OrderLines.ToList();

                Console.WriteLine("┌──────────────────────────────┬────────────────────────────────────────┐");
                Console.WriteLine("│ ExternalParcelIdentifier     │ All Quantities > 50?                   │");
                Console.WriteLine("├──────────────────────────────┼────────────────────────────────────────┤");

                foreach (var parcel in parcels)
                {
                    var parcelOrderLines = orderLines.Where(ol => ol.ParcelIdFk == parcel.ParcelId).ToList();
                    bool allGreaterThan50 = parcelOrderLines.Any() && parcelOrderLines.All(ol => ol.QuantityShipped > 50);
                    string message = allGreaterThan50 ? "Yes" : "No";

                    Console.WriteLine($"│ {parcel.ExternalParcelIdentifier,-28} │ {message,-38} │");
                }
                Console.WriteLine("└──────────────────────────────┴────────────────────────────────────────┘");
            }
        }

        static void Question7()
        {
            Console.WriteLine("Question 7: Combine shipments using Union\n");

            using (var context = new ShipmentContext())
            {
                // Load data into memory
                var shipments = context.Shipments.Include(s => s.Parcels).ToList();
                var orderLines = context.OrderLines.ToList();

                // Group 1: Shipments with order lines having QuantityShipped >= 400
                var group1 = shipments
                    .Where(s => s.Parcels != null && s.Parcels.Any(p =>
                        orderLines.Any(ol => ol.ParcelIdFk == p.ParcelId && ol.QuantityShipped >= 400)))
                    .Select(s => new { s.ShipmentNumber, s.ShipmentDate });

                // Group 2: Shipments with order lines having QuantityShipped < 200
                var group2 = shipments
                    .Where(s => s.Parcels != null && s.Parcels.Any(p =>
                        orderLines.Any(ol => ol.ParcelIdFk == p.ParcelId && ol.QuantityShipped < 200)))
                    .Select(s => new { s.ShipmentNumber, s.ShipmentDate });

                var result = group1.Union(group2).ToList();

                Console.WriteLine("┌─────────────────┬──────────────────────┐");
                Console.WriteLine("│ ShipmentNumber  │ ShipmentDate         │");
                Console.WriteLine("├─────────────────┼──────────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ShipmentNumber,-15} │ {item.ShipmentDate.ToShortDateString(),-20} │");
                }
                Console.WriteLine("└─────────────────┴──────────────────────┘");
            }
        }

        static void Question8()
        {
            Console.WriteLine("Question 8: Join shipments with parcels (total quantity)\n");

            using (var context = new ShipmentContext())
            {
                var shipments = context.Shipments.ToList();
                var parcels = context.Parcels.ToList();
                var orderLines = context.OrderLines.ToList();

                var result = shipments
                    .GroupJoin(parcels,
                               s => s.ShipmentId,
                               p => p.ShipmentId,
                               (s, ps) => new
                               {
                                   s.ShipmentNumber,
                                   TotalQuantity = ps.Sum(p => orderLines.Where(ol => ol.ParcelIdFk == p.ParcelId).Sum(ol => ol.QuantityShipped))
                               })
                    .ToList();

                Console.WriteLine("┌─────────────────┬──────────────────┐");
                Console.WriteLine("│ ShipmentNumber  │ Total Quantity   │");
                Console.WriteLine("├─────────────────┼──────────────────┤");
                foreach (var item in result)
                {
                    Console.WriteLine($"│ {item.ShipmentNumber,-15} │ {item.TotalQuantity,-16} │");
                }
                Console.WriteLine("└─────────────────┴──────────────────┘");
            }
        }

        static void Question9()
        {
            Console.WriteLine("Question 9: Aggregate total quantity across all order lines\n");

            using (var context = new ShipmentContext())
            {
                var quantities = context.OrderLines.Select(ol => ol.QuantityShipped).ToList();
                var totalQuantity = quantities.Any() ? quantities.Aggregate((total, next) => total + next) : 0;

                Console.WriteLine("┌────────────────────────────────┐");
                Console.WriteLine("│ Total Quantity (All Orders)    │");
                Console.WriteLine("├────────────────────────────────┤");
                Console.WriteLine($"│ {totalQuantity,-30} │");
                Console.WriteLine("└────────────────────────────────┘");
            }
        }
    }
}