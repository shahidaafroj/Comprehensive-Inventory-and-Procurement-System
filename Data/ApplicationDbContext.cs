using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace FinalProject_R62_GA.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<UnitSet> UnitSets { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<PackSize> PackSizes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<GRN> GRNs { get; set; }
        public DbSet<GRNItem> GRNItems { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<LocationComponent> LocationComponents { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Aisle> Aisles { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Rack> Racks { get; set; }
        public DbSet<Shelf> Shelves { get; set; }
        public DbSet<Bin> Bins { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Requisition> Requisitions { get; set; }
        public DbSet<RequisitionItem> RequisitionItems { get; set; }
        public DbSet<PurchaseRequisition> PurchaseRequisitions { get; set; }
        public DbSet<PurchaseRequisitionItem> PurchaseRequisitionItems { get; set; }
        public DbSet<RequisitionIssue> RequisitionIssues { get; set; }
        public DbSet<RequisitionIssueItem> RequisitionIssueItems { get; set; }
        public DbSet<GatePass> GatePasses { get; set; }
        public DbSet<GatePassItem> GatePassItems { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        public DbSet<WasteManagement> WasteManagements { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //WaseManagement
            modelBuilder.Entity<WasteManagement>()
            .HasOne(w => w.Stock)
            .WithMany()
            .HasForeignKey(w => w.StockId)
            .OnDelete(DeleteBehavior.Restrict);

            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department
                { DepartmentId = 1, DepartmentName = "HR", Remarks = "Handles recruitment and employee welfare" },
                new Department 
                { DepartmentId = 2, DepartmentName = "Admin", Remarks = "Manages overall administration" },
                new Department 
                { DepartmentId = 3, DepartmentName = "Store", Remarks = "Responsible for inventory and goods" },
                new Department { DepartmentId = 4, DepartmentName = "Purchase", Remarks = "Handles purchasing activities" }
            );

            // Seed Designations
            modelBuilder.Entity<Designation>().HasData(
                new Designation 
                { DesignationId = 1, DesignationName = "HR Manager", Remarks = "Responsible for HR activities" },
                new Designation 
                { DesignationId = 2, DesignationName = "Admin Officer", Remarks = "Handles administrative tasks" },
                new Designation 
                { DesignationId = 3, DesignationName = "Store Keeper", Remarks = "Manages inventory and storage" },
                new Designation
                { DesignationId = 4, DesignationName = "Purchase Executive", Remarks = "Manages procurement" }
            );

            // Seed Employees (with DesignationId instead of Designation)
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    EmployeeName = "Md. Anisur Rahman",
                    DesignationId = 1, // HR Manager
                    DepartmentId = 1,  // HR Department
                    EmployeeEmail = "anisur.hr@example.com",
                    EmployeePhone = "01711111111",
                    Remarks = "Senior HR professional",
                    ImagePath = "/Images/Employees/Anis.jpg"
                },
                new Employee
                {
                    EmployeeId = 2,
                    EmployeeName = "Nasrin Jahan",
                    DesignationId = 2, // Admin Officer
                    DepartmentId = 2,   // Admin Department
                    EmployeeEmail = "nasrin.admin@example.com",
                    EmployeePhone = "01722222222",
                    Remarks = "Oversees office operations",
                    ImagePath = "/Images/Employees/sample.jpg"
                },
                new Employee
                {
                    EmployeeId = 3,
                    EmployeeName = "Rahim Uddin",
                    DesignationId = 3, // Store Keeper
                    DepartmentId = 3,   // Store Department
                    EmployeeEmail = "rahim.store@example.com",
                    EmployeePhone = "01733333333",
                    Remarks = "Manages physical inventory",
                    ImagePath = "/Images/Employees/my.jpg"
                },
                new Employee
                {
                    EmployeeId = 4,
                    EmployeeName = "Karim Hossain",
                    DesignationId = 4, // Purchase Executive
                    DepartmentId = 4,  // Purchase Department
                    EmployeeEmail = "karim.purchase@example.com",
                    EmployeePhone = "01744444444",
                    Remarks = "Handles vendor communication",
                    ImagePath = "/Images/Employees/my.jpg"
                }
            );



            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Stationery" },
                new Category { CategoryId = 3, CategoryName = "Furniture" },
                new Category { CategoryId = 4, CategoryName = "Grocery" }
            );

            // Seed SubCategories
            modelBuilder.Entity<SubCategory>().HasData(
                new SubCategory { SubCategoryId = 1, SubCategoryName = "Mobile Phones", CategoryId = 1 },
                new SubCategory { SubCategoryId = 2, SubCategoryName = "Laptops", CategoryId = 1 },
                new SubCategory { SubCategoryId = 3, SubCategoryName = "Pens", CategoryId = 2 },
                new SubCategory { SubCategoryId = 4, SubCategoryName = "Notebooks", CategoryId = 2 },
                new SubCategory { SubCategoryId = 5, SubCategoryName = "Chairs", CategoryId = 3 },
                new SubCategory { SubCategoryId = 6, SubCategoryName = "Tables", CategoryId = 3 },
                new SubCategory { SubCategoryId = 7, SubCategoryName = "Rice", CategoryId = 4 },
                new SubCategory { SubCategoryId = 8, SubCategoryName = "Oil", CategoryId = 4 }
            );

            // Seed Brands
            modelBuilder.Entity<Brand>().HasData(
                new Brand { BrandId = 1, BrandName = "Samsung" },
                new Brand { BrandId = 2, BrandName = "Apple" },
                new Brand { BrandId = 3, BrandName = "HP" },
                new Brand { BrandId = 4, BrandName = "BIC" },
                new Brand { BrandId = 5, BrandName = "ACI" },
                new Brand { BrandId = 6, BrandName = "RFL" }
            );

            // Seed UnitSets
            modelBuilder.Entity<UnitSet>().HasData(
                new UnitSet 
                { UnitSetId = 1, NameOfUnitSet = "Weight Units", Description = "Units related to weight (kg, gram, etc.)", Remarks = "Common in grocery and raw material." },
                new UnitSet
                { UnitSetId = 2, NameOfUnitSet = "Volume Units", Description = "Units for liquid or volume (liter, ml, etc.)", Remarks = "Used in beverages and chemicals." },
                new UnitSet { UnitSetId = 3, NameOfUnitSet = "Piece Units", Description = "Units based on individual pieces (pcs, dozen)", Remarks = "Used for countable items like electronics." }
            );

            // Seed Units
            modelBuilder.Entity<Unit>().HasData(
                new Unit
                { UnitId = 1, NameOfUnit = "Kilogram", UnitSetId = 1, UnitFactor = 1.0, IsBaseUnit = true, Description = "Base unit for weight", Remarks = "Common unit in grocery and materials." },
                new Unit
                { UnitId = 2, NameOfUnit = "Gram", UnitSetId = 1, UnitFactor = 0.001, IsBaseUnit = false, Description = "Subunit of kilogram", Remarks = "Used for smaller weights." },
                new Unit 
                { UnitId = 3, NameOfUnit = "Liter", UnitSetId = 2, UnitFactor = 1.0, IsBaseUnit = true, Description = "Base unit for volume", Remarks = "Common unit for liquids." },
                new Unit 
                { UnitId = 4, NameOfUnit = "Milliliter", UnitSetId = 2, UnitFactor = 0.001, IsBaseUnit = false, Description = "Subunit of liter", Remarks = "Used for smaller liquid measurements." },
                new Unit
                { UnitId = 5, NameOfUnit = "Piece", UnitSetId = 3, UnitFactor = 1.0, IsBaseUnit = true, Description = "Unit for individual items", Remarks = "Used for countable items like electronics." },
                new Unit 
                { UnitId = 6, NameOfUnit = "Dozen", UnitSetId = 3, UnitFactor = 12.0, IsBaseUnit = false, Description = "Unit for 12 pieces", Remarks = "Common unit for packaging small items." }
            );

            // Seed PackSizes
            modelBuilder.Entity<PackSize>().HasData(
                new PackSize { PackSizeId = 1, Size = "Small" },
                new PackSize { PackSizeId = 2, Size = "Medium" },
                new PackSize { PackSizeId = 3, Size = "Large" },
                new PackSize { PackSizeId = 4, Size = "Extra Large" }
            );

            // Seed Items
            modelBuilder.Entity<Item>().HasData(
                new Item
                {
                    ItemId = 1,
                    ItemCode = "Item-101",
                    ItemName = "Samsung Laptops Small",
                    CategoryId = 1,              // ✅ Electronics
                    SubCategoryId = 2,           // ✅ Laptops (Electronics)
                    BrandId = 1,                 // ✅ Samsung
                    UnitId = 5,                  // ✅ Piece
                    PackSizeId = 1               // ✅ Small
                },

                new Item
                {
                    ItemId = 2,
                    ItemCode = "Item-102",
                    ItemName = "Apple Mobile Phone Medium",
                    CategoryId = 1,              // ✅ Electronics
                    SubCategoryId = 1,           // ✅ Mobile Phones (Electronics)
                    BrandId = 2,                 // ✅ Apple
                    UnitId = 5,                  // ✅ Piece
                    PackSizeId = 2               // ✅ Medium
                },
                
                new Item
                {
                    ItemId = 3,
                    ItemCode = "Item-103",
                    ItemName = "HP Pens Large",
                    CategoryId = 2,              // ✅ Stationery
                    SubCategoryId = 3,           // ✅ Pens (Stationery)
                    BrandId = 3,                 // ✅ HP
                    UnitId = 5,                  // ✅ Piece
                    PackSizeId = 3               // ✅ Large
                }
            );

            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier 
                { SupplierId = 1, SupplierName = "ABC Supplies Ltd.", ContactNo = "0123456789", EmailAddress = "contact@abcsupplies.com" },

                new Supplier 
                { SupplierId = 2, SupplierName = "XYZ Electronics", ContactNo = "0987654321", EmailAddress = "sales@xyzelectronics.com" },
                new Supplier
                { SupplierId = 3, SupplierName = "Global Traders", ContactNo = "0147258369", EmailAddress = "info@globaltraders.com" }
            );

            // Seed Warehouse
            modelBuilder.Entity<Warehouse>().HasData(
                new Warehouse
                {
                    WarehouseId = 1,
                    Name = "Nasirabad",
                    Address = "East Nasibad,Ctg"
                },
                new Warehouse
                {
                    WarehouseId = 2,
                    Name = "Juahan Ent",
                    Address = "2no gate,Ctg"
                }
            );

            // Seed Aisles
            modelBuilder.Entity<Aisle>().HasData(
                new Aisle
                {
                    AisleId = 1,
                    AisleName = "A-01",
                    Remarks = "Electronics Section",
                    WarehouseId = 1
                },
                new Aisle
                {
                    AisleId = 2,
                    AisleName = "A-02",
                    Remarks = "Stationery Section",
                    WarehouseId = 2
                }
            );

            // Seed Zones
            modelBuilder.Entity<Zone>().HasData(
                new Zone
                {
                    ZoneId = 1,
                    ZoneName = "Z-01",
                    Remarks = "Incoming Items Area",
                    WarehouseId = 1
                },
                new Zone
                {
                    ZoneId = 2,
                    ZoneName = "Z-02",
                    Remarks = "Outgoing Items Area",
                    WarehouseId = 2
                }
            );

            // Seed Racks
            modelBuilder.Entity<Rack>().HasData(
                new Rack
                {
                    RackId = 1,
                    RackName = "R-01",
                    Remarks = "Small Items Storage",
                    WarehouseId = 1
                },
                new Rack
                {
                    RackId = 2,
                    RackName = "R-02",
                    Remarks = "Bulky Items Storage",
                    WarehouseId = 2
                }
            );

            // Seed Shelves
            modelBuilder.Entity<Shelf>().HasData(
                new Shelf
                {
                    ShelfId = 1,
                    ShelfName = "S-1A",
                    Remarks = "Top Shelf",
                    WarehouseId = 1
                },
                new Shelf
                {
                    ShelfId = 2,
                    ShelfName = "S-1B",
                    Remarks = "Middle Shelf",
                    WarehouseId = 2
                }
            );

            // Seed Bins
            modelBuilder.Entity<Bin>().HasData(
                new Bin
                {
                    BinId = 1,
                    BinName = "Bin-001",
                    Remarks = "Fast-Moving Items",
                    WarehouseId = 2
                },
                new Bin
                {
                    BinId = 2,
                    BinName = "Bin-002",
                    Remarks = "Slow-Moving Items",
                    WarehouseId = 1
                }
            );

            // Seed LocationComponents
            modelBuilder.Entity<LocationComponent>().HasData(
                new LocationComponent
                {
                    LocationComponentId = 1,
                    WarehouseId = 1,
                    AisleId = 1,      // Aisle A - Warehouse 1
                    ZoneId = 1,       // Z-01 - Warehouse 1
                    RackId = 1,       // R-01 - Warehouse 1
                    ShelfId = 1,      // S-1A - Warehouse 1
                    BinId = 2,        // Bin-002 - Warehouse 1
                    Location = "A-01 > Z-01 > R-01 > S-1A > Bin-002"
                },
                new LocationComponent
                {
                    LocationComponentId = 2,
                    WarehouseId = 2,
                    AisleId = 2,      // Aisle B - Warehouse 2
                    ZoneId = 2,       // Z-02 - Warehouse 2
                    RackId = 2,       // R-02 - Warehouse 2
                    ShelfId = 2,      // S-1B - Warehouse 2
                    BinId = 1,        // Bin-001 - Warehouse 2
                    Location = "A-02 > Z-02 > R-02 > S-1B > Bin-001"
                }
            );

            // Seed Requisitions
            modelBuilder.Entity<Requisition>().HasData(
                new Requisition
                {
                    RequisitionId = 1,
                    RequisitionNumber = "REQ-20250506-0001",
                    RequisitionDate = new DateTime(2025, 5, 1),                   
                    EmployeeId = 1,         // Md. Anisur Rahman
                    Status = "Pending",
                    Remarks = "Requisition for new laptops and phones"
                },
                new Requisition
                {
                    RequisitionId = 2,
                    RequisitionNumber = "REQ-20250506-0002",
                    RequisitionDate = new DateTime(2025, 5, 3),
                    EmployeeId = 2,         // Nasrin Jahan
                    Status = "Pending",
                    Remarks = "Stationery supplies for office"
                }
            );

            // Seed RequisitionItems
            modelBuilder.Entity<RequisitionItem>().HasData(
                new RequisitionItem
                {
                    RequisitionItemId = 1,
                    RequisitionId = 1,
                    ItemId = 1,            // Samsung Laptops Small
                    UnitId = 5,
                    QuantityRequested = 15,
                    QuantityIssued = 0,
                    IsFullyIssued = false,
                    Remarks = "For new HR staff"
                },
                new RequisitionItem
                {
                    RequisitionItemId = 2,
                    RequisitionId = 1,
                    ItemId = 2,            // Apple Mobile Phone Medium
                    UnitId = 5,
                    QuantityRequested = 20,
                    QuantityIssued = 0,
                    IsFullyIssued = false,
                    Remarks = "For departmental heads"
                },
                new RequisitionItem
                {
                    RequisitionItemId = 3,
                    RequisitionId = 2,
                    ItemId = 3,            // HP Pens Large
                    UnitId = 5,
                    QuantityRequested = 12,
                    QuantityIssued = 0,
                    IsFullyIssued = false,
                    Remarks = "For administrative usage"
                }
            );

            // Seed Stock
            modelBuilder.Entity<Stock>().HasData(
                new Stock
                {
                    StockId = 1,
                    ItemId = 1,                // Samsung Laptops Small
                    UnitId = 5,                // Piece
                    Quantity = 100,            // Example stock quantity
                    WarehouseId = 1,           // Nasirabad
                    LocationComponentId = 1    // A-01 > Z-01 > R-01 > S-1A > Bin-002
                },
                new Stock
                {
                    StockId = 2,
                    ItemId = 2,                // Apple Mobile Phone Medium
                    UnitId = 5,                // Piece
                    Quantity = 50,
                    WarehouseId = 2,           // Juahan Ent
                    LocationComponentId = 2    // A-02 > Z-02 > R-02 > S-1B > Bin-001
                },
                new Stock
                {
                    StockId = 3,
                    ItemId = 3,                // HP Pens Large
                    UnitId = 5,                // Piece
                    Quantity = 200,
                    WarehouseId = 1,           // Nasirabad
                    LocationComponentId = 1    // A-01 > Z-01 > R-01 > S-1A > Bin-002
                }
            );

            // Seed Currency
            modelBuilder.Entity<Currency>().HasData(
                new Currency
                {
                    CurrencyId = 1,
                    NameOfCurrency = "USD",
                    SymbolOfCurrency = "$",
                    ExchangeRate = 1,
                    IsBaseCurrency = true,
                    Description = "Base Currency",
                    Remarks = ""
                },
                new Currency
                {
                    CurrencyId = 2,
                    NameOfCurrency = "BDT",
                    SymbolOfCurrency = "tk",
                    ExchangeRate = 122,
                    IsBaseCurrency = false,
                    Description = null,
                    Remarks = null
                },
                new Currency
                {
                    CurrencyId = 3,
                    NameOfCurrency = "Yuan",
                    SymbolOfCurrency = "CN¥",
                    ExchangeRate = 7.29,
                    IsBaseCurrency = false,
                    Description = null,
                    Remarks = null
                },
                new Currency
                {
                    CurrencyId = 4,
                    NameOfCurrency = "YEN",
                    SymbolOfCurrency = "¥",
                    ExchangeRate = 143.96,
                    IsBaseCurrency = false,
                    Description = null,
                    Remarks = null
                }
            );

            //Seed PurchaseOrder
            modelBuilder.Entity<PurchaseOrder>().HasData(
                new PurchaseOrder
                {
                    PurchaseOrderId = 1,
                    SupplierId = 1,
                    PONo = "PO-2025-01",
                    POManualNumber = "PO-Manual-001",
                    OrderDate = new DateTime(2025, 5, 22),
                    Remarks = "Urgent order",
                    ExpectedDeliveryDate = new DateTime(2025, 5, 26),
                    WarehouseId = 1,
                    CurrencyId = 1
                },
                new PurchaseOrder
                {
                    PurchaseOrderId = 2,
                    SupplierId = 2,
                    PONo = "PO-2025-02",
                    POManualNumber = "PO-Manual-002",
                    OrderDate = new DateTime(2025, 6, 1),
                    Remarks = "Normal priority",
                    ExpectedDeliveryDate = new DateTime(2025, 6, 7),
                    WarehouseId = 2,
                    CurrencyId = 2
                }
            );

            //Seed PurchaseOrderItem
            modelBuilder.Entity<PurchaseOrderItem>().HasData(
                new PurchaseOrderItem
                {
                    PurchaseOrderItemId = 1,
                    PurchaseOrderId = 1,
                    ItemId = 1,
                    Quantity = 100,
                    Price = 50,
                    UnitId = 1
                },
                new PurchaseOrderItem
                {
                    PurchaseOrderItemId = 2,
                    PurchaseOrderId = 1,
                    ItemId = 2,
                    Quantity = 200,
                    Price = 30,
                    UnitId = 2
                },
                new PurchaseOrderItem
                {
                    PurchaseOrderItemId = 3,
                    PurchaseOrderId = 2,
                    ItemId = 3,
                    Quantity = 50,
                    Price = 75,
                    UnitId = 1
                }
            );

            //// Seed GatePasses
            //modelBuilder.Entity<GatePass>().HasData(
            //    new GatePass
            //    {
            //        GatePassId = 1,
            //        GatePassNumber = "GP-2023-001",
            //        Type = GatePassType.Incoming,
            //        IssueDate = new DateTime(2023, 10, 1),
            //        ValidUntilDate = new DateTime(2023, 10, 8),
            //        PurchaseOrderId = 1,
            //        SupplierId = 1,
            //        VehicleNo = "Dhaka Metro KA-1234",
            //        DriverName = "Ikramul Hasan",
            //        IssuedByEmployeeId = 3,
            //        ApprovedByEmployeeId = 2,
            //        Status = GatePassStatus.Approved,
            //        Remarks = "Electronics Item",
            //        WarehouseId = 1              // Nasirabad Warehouse
            //    },
            //    new GatePass
            //    {
            //        GatePassId = 2,
            //        GatePassNumber = "GP-2023-002",
            //        Type = GatePassType.Outgoing,
            //        IssueDate = new DateTime(2023, 10, 5),
            //        ValidUntilDate = new DateTime(2023, 10, 7),
            //        VehicleNo = "Ctg Metro Kha-5859",
            //        DriverName = "Rashed",
            //        IssuedByEmployeeId = 4,
            //        Status = GatePassStatus.Pending,
            //        Remarks = "Official",
            //        WarehouseId = 2              // Juahan Ent Warehouse
            //    }
            //);

            //// Seed GatePassItems
            //modelBuilder.Entity<GatePassItem>().HasData(
            //    // GatePass 1 (Incoming) Item
            //    new GatePassItem
            //    {
            //        GatePassItemId = 1,
            //        ItemId = 1,
            //        Quantity = 5,
            //        GatePassId = 1
            //    },
            //    new GatePassItem
            //    {
            //        GatePassItemId = 2,
            //        ItemId = 2,
            //        Quantity = 10,
            //        GatePassId = 1
            //    },

            //    // GatePass 2 (Outgoing) এর আইটেম
            //    new GatePassItem
            //    {
            //        GatePassItemId = 3,
            //        ItemId = 3,
            //        Quantity = 20,
            //        GatePassId = 2
            //    }
            //);
        }
    }
}
