using System;

namespace LogisticsSystem
{
    // [OOP CONCEPT: INHERITANCE] - WAREHOUSEITEM IS A BASE CLASS FOR DIFFERENT KINDS OF ITEMS STORED IN THE WAREHOUSE.
    public abstract class WarehouseItem
    {
        // [OOP CONCEPT: ENCAPSULATION] - ID AND NAME ARE PRIVATE FIELDS; EXPOSED VIA PUBLIC PROPERTIES TO CONTROL ACCESS.
        private int _id;
        private string _name;

        // [OOP CONCEPT: ENCAPSULATION] - ID PROPERTY PROVIDES READ-ONLY ACCESS OUTSIDE THE CLASS
        public int ID { get { return _id; } private set { _id = value; } }
        // [OOP CONCEPT: ENCAPSULATION] - NAME PROPERTY PROVIDES READ-ONLY ACCESS OUTSIDE THE CLASS
        public string Name { get { return _name; } private set { _name = value; } }

        protected WarehouseItem(int id, string name)
        {
            _id = id;
            _name = name;
        }

        // [OOP CONCEPT: POLYMORPHISM] - VIRTUAL METHOD TO BE OVERRIDDEN BY DERIVED CLASSES TO PROVIDE TYPE-SPECIFIC DETAILS.
        public virtual string GetItemDetails()
        {
            return $"[{ID}] {Name}";
        }
    }

    // [OOP CONCEPT: INHERITANCE] - PRODUCT DERIVES FROM WAREHOUSEITEM AND ADDS STOCK MANAGEMENT.
    public class Product : WarehouseItem
    {
        // [OOP CONCEPT: ENCAPSULATION] - STOCK LEVEL IS A PRIVATE FIELD; EXTERNAL CODE CANNOT SET IT DIRECTLY.
        private int _stockLevel;

        // [OOP CONCEPT: ENCAPSULATION] - PRICE IS EXPOSED WITH A PUBLIC GETTER AND PRIVATE SETTER TO PREVENT EXTERNAL MODIFICATION.
        public double Price { get; private set; }

        // [OOP CONCEPT: ENCAPSULATION] - STOCKLEVEL IS READ-ONLY FROM OUTSIDE; MODIFICATIONS HAPPEN ONLY VIA ADDSTOCK/REMOVESTOCK METHODS.
        public int StockLevel { get { return _stockLevel; } private set { _stockLevel = value; } }

        // PARAMETERLESS CONSTRUCTOR FOR DESERIALIZATION
        public Product() : base(0, string.Empty) { }

        // CONSTRUCTOR
        public Product(int id, string name, double price, int initialStock)
            : base(id, name)
        {
            if (price < 0) throw new ArgumentException("Price cannot be negative.");
            Price = price;
            _stockLevel = Math.Max(0, initialStock);
        }

        // [OOP CONCEPT: ENCAPSULATION] - ADDSTOCK IS THE ONLY METHOD TO INCREASE STOCK. IT VALIDATES INPUT.
        public void AddStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount to add must be positive.");
            _stockLevel += amount;
        }

        // [OOP CONCEPT: ENCAPSULATION] - REMOVESTOCK IS THE ONLY WAY TO DECREASE STOCK AND THROWS IF INSUFFICIENT.
        // [OOP CONCEPT: EXCEPTION HANDLING] - THROW IF TRYING TO REMOVE MORE THAN AVAILABLE TO PREVENT NEGATIVE STOCK.
        public void RemoveStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount to remove must be positive.");
            if (amount > _stockLevel)
                throw new InvalidOperationException($"Insufficient stock. Available: {_stockLevel}, requested: {amount}");
            _stockLevel -= amount;
        }

        // [OOP CONCEPT: POLYMORPHISM] - OVERRIDE TO SHOW PRICE AND STOCK.
        public override string GetItemDetails()
        {
            return $"[{ID}] {Name} - Price: {Price:C2} - Stock: {StockLevel}";
        }

        // HELPER PROPERTY FOR UI BINDING
        public string DisplayName { get { return GetItemDetails(); } }
    }

    // [OOP CONCEPT: INHERITANCE] - PERISHABLEITEM EXTENDS PRODUCT AND ADDS EXPIRATIONDATE.
    public class PerishableItem : Product
    {
        public DateTime ExpirationDate { get; private set; }

        public PerishableItem() : base() { }

        public PerishableItem(int id, string name, double price, int initialStock, DateTime expiration)
            : base(id, name, price, initialStock)
        {
            ExpirationDate = expiration;
        }

        // [OOP CONCEPT: POLYMORPHISM] - INCLUDE EXPIRATION INFO.
        public override string GetItemDetails()
        {
            return base.GetItemDetails() + $" - Expires: {ExpirationDate:yyyy-MM-dd}";
        }
    }

    // [OOP CONCEPT: INHERITANCE] - ELECTRONICSITEM EXTENDS PRODUCT AND ADDS WARRANTYPERIOD.
    public class ElectronicsItem : Product
    {
        public TimeSpan WarrantyPeriod { get; private set; }

        public ElectronicsItem() : base() { }

        public ElectronicsItem(int id, string name, double price, int initialStock, TimeSpan warranty)
            : base(id, name, price, initialStock)
        {
            WarrantyPeriod = warranty;
        }

        // [OOP CONCEPT: POLYMORPHISM] - INCLUDE WARRANTY INFO.
        public override string GetItemDetails()
        {
            return base.GetItemDetails() + $" - Warranty: {WarrantyPeriod.Days} days";
        }
    }
}

