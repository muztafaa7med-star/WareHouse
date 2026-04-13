namespace LogisticsSystem
{
    // 3. Base Class (Inheritance)
    public abstract class Vehicle
    {
        public string PlateNumber { get; set; }
        public double Capacity { get; set; }
        public double BaseDeliveryCost { get; set; }

        public Vehicle(string plateNumber, double capacity, double baseCost)
        {
            PlateNumber = plateNumber;
            Capacity = capacity;
            BaseDeliveryCost = baseCost;
        }

        // Polymorphism: دالة فاضية (Abstract) بنجبر أي كلاس يورثها إنه يكتب الكود بتاعها بطريقته
        public abstract double CalculateDeliveryCost(double distance);
    }

    // 4. Derived Class 1: Truck (شاحنة للمسافات الطويلة أو الحمولات التقيلة)
    public class Truck : Vehicle
    {
        // Constructor بيباصي الداتا للـ Base class
        public Truck(string plateNumber, double capacity, double baseCost)
            : base(plateNumber, capacity, baseCost) { }

        // Override: هنا بنطبق الـ Polymorphism.. الشاحنة تكلفتها في الكيلومتر أعلى
        public override double CalculateDeliveryCost(double distance)
        {
            // نفترض إن تكلفة الكيلومتر للشاحنة 10.5
            return BaseDeliveryCost + (distance * 10.5);
        }
    }

    // 5. Derived Class 2: Van (عربية صغيرة للتوصيل السريع)
    public class Van : Vehicle
    {
        public Van(string plateNumber, double capacity, double baseCost)
            : base(plateNumber, capacity, baseCost) { }

        // Override: الفان تكلفتها أقل في الكيلومتر
        public override double CalculateDeliveryCost(double distance)
        {
            // تكلفة الكيلومتر للفان 5.0
            return BaseDeliveryCost + (distance * 5.0);
        }
    }
}