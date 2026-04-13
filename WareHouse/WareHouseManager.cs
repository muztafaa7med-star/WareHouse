using System;
using System.Collections.Generic;
using System.IO;
// Prefer Newtonsoft.Json when available for nicer files; fall back to CSV-like if not.

namespace LogisticsSystem
{
    public class WarehouseManager
    {
        // استخدام List هنا يعتبر Dynamic Array of Objects
        public List<Product> Products { get; private set; }
        public List<Vehicle> Vehicles { get; private set; }
        public List<Order> Orders { get; private set; }

        // مسار الملف اللي هنسيف فيه
        private readonly string filePath = "products.json";

        public WarehouseManager()
        {
            Products = new List<Product>();
            Vehicles = new List<Vehicle>();
            Orders = new List<Order>();
        }

        // Vehicle management
        public void AddVehicle(string type, string plateNumber, double capacity, double baseCost)
        {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Plate number required");

            Vehicle v;
            if (type == "Truck")
                v = new Truck(plateNumber, capacity, baseCost);
            else
                v = new Van(plateNumber, capacity, baseCost);

            Vehicles.Add(v);
        }

        // Simple CSV save/load for vehicles
        public void SaveVehiclesToFile(string path = "vehicles.csv")
        {
            try
            {
                var lines = new List<string>();
                foreach (var v in Vehicles)
                {
                    var type = v is Truck ? "Truck" : "Van";
                    lines.Add($"{type}|{v.PlateNumber}|{v.Capacity}|{v.BaseDeliveryCost}");
                }
                File.WriteAllLines(path, lines);
            }
            catch (Exception ex)
            {
                throw new IOException($"Error saving vehicles: {ex.Message}");
            }
        }

        public void LoadVehiclesFromFile(string path = "vehicles.csv")
        {
            try
            {
                Vehicles.Clear();
                if (!File.Exists(path))
                    return;
                var lines = File.ReadAllLines(path);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        var type = parts[0];
                        var plate = parts[1];
                        if (double.TryParse(parts[2], out double cap) && double.TryParse(parts[3], out double cost))
                        {
                            AddVehicle(type, plate, cap, cost);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"Error loading vehicles: {ex.Message}");
            }
        }

        // Orders management
        public void CreateOrder(int orderId, int productId, string vehiclePlate, double distance)
        {
            var product = Products.Find(p => p.ID == productId);
            if (product == null) throw new ArgumentException("Product not found");
            var vehicle = Vehicles.Find(v => v.PlateNumber == vehiclePlate);
            if (vehicle == null) throw new ArgumentException("Vehicle not found");
            // Use encapsulated stock management
            try
            {
                product.RemoveStock(1);
            }
            catch (InvalidOperationException)
            {
                throw; // bubble up insufficient stock
            }

            double cost = vehicle.CalculateDeliveryCost(distance);
            var order = new Order(orderId, productId, vehiclePlate, distance, cost, OrderStatus.Pending);
            Orders.Add(order);
        }

        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var ord = Orders.Find(o => o.OrderID == orderId);
            if (ord == null) throw new ArgumentException("Order not found");
            ord.Status = status;
        }

        public void SaveOrdersToFile(string path = "orders.csv")
        {
            try
            {
                var lines = new List<string>();
                foreach (var o in Orders)
                {
                    lines.Add($"{o.OrderID}|{o.ProductID}|{o.VehiclePlate}|{o.Distance}|{o.Cost}|{o.Status}");
                }
                File.WriteAllLines(path, lines);
            }
            catch (Exception ex)
            {
                throw new IOException($"Error saving orders: {ex.Message}");
            }
        }

        public void LoadOrdersFromFile(string path = "orders.csv")
        {
            try
            {
                Orders.Clear();
                if (!File.Exists(path)) return;
                var lines = File.ReadAllLines(path);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    if (parts.Length >= 6 && int.TryParse(parts[0], out int oid)
                        && int.TryParse(parts[1], out int pid)
                        && double.TryParse(parts[3], out double dist)
                        && double.TryParse(parts[4], out double cost)
                        && Enum.TryParse(parts[5], out OrderStatus status))
                    {
                        Orders.Add(new Order(oid, pid, parts[2], dist, cost, status));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"Error loading orders: {ex.Message}");
            }
        }

        // 1. دالة إضافة منتج (تطبيق الـ Exception Handling)
        public void AddProduct(int id, string name, double price, int qty)
        {
            // Validation: بنتشيك على الداتا قبل ما نشتغل بيها
            if (price <= 0 || qty < 0)
            {
                // بنرمي Exception لو اليوزر دخل داتا غلط
                throw new ArgumentException("السعر أو الكمية غير صالحة. راجع الأرقام اللي دخلتها.");
            }

            Products.Add(new Product(id, name, price, qty));
        }

        // 2. تطبيق الـ File Handling: حفظ الداتا (Serialization)
        public void SaveProductsToFile()
        {
            try
            {
                // Try using Newtonsoft.Json if available
                try
                {
                    // attempt to use Newtonsoft.Json if available at runtime
                    var jsonConvertType = Type.GetType("Newtonsoft.Json.JsonConvert, Newtonsoft.Json");
                    if (jsonConvertType != null)
                    {
                        var formattingType = Type.GetType("Newtonsoft.Json.Formatting, Newtonsoft.Json");
                        var formattingIndented = Enum.Parse(formattingType, "Indented");
                        var serializeMethod = jsonConvertType.GetMethod("SerializeObject", new Type[] { typeof(object), formattingType });
                        var json = (string)serializeMethod.Invoke(null, new object[] { Products, formattingIndented });
                        File.WriteAllText(filePath, json);
                    }
                    else
                    {
                        throw new InvalidOperationException("Newtonsoft not available");
                    }
                }
                catch
                {
                    // Fallback to CSV-like serialization: ID|Name|Price|Quantity per line
                    var lines = new List<string>();
                    foreach (var p in Products)
                    {
                        // Escape pipe characters in name
                        var safeName = p.Name?.Replace("|", "\\|") ?? string.Empty;
                        lines.Add($"{p.ID}|{safeName}|{p.Price}|{p.StockLevel}");
                    }
                    File.WriteAllLines(filePath, lines);
                }
            }
            catch (Exception ex)
            {
                // بنمسك أي إيرور يحصل (زي إن مفيش مساحة أو مفيش صلاحيات)
                throw new IOException($"حصلت مشكلة في حفظ الملف: {ex.Message}");
            }
        }

        // 3. تطبيق الـ File Handling: قراية الداتا (Deserialization)
        public void LoadProductsFromFile()
        {
            try
            {
                // بنتأكد الأول إن الفايل موجود عشان البرنامج ميضربش
                if (File.Exists(filePath))
                {
                    // Try JSON first
                    var text = File.ReadAllText(filePath);
                    try
                    {
                        var jsonConvertType = Type.GetType("Newtonsoft.Json.JsonConvert, Newtonsoft.Json");
                        if (jsonConvertType != null)
                        {
                            var deserializeMethod = jsonConvertType.GetMethod("DeserializeObject", new Type[] { typeof(string) });
                            var prodList = (List<Product>)deserializeMethod.Invoke(null, new object[] { text });
                            if (prodList != null)
                                Products = prodList;
                        }
                        else
                        {
                            throw new InvalidOperationException("Newtonsoft not available");
                        }
                    }
                    catch
                    {
                        // Fallback to CSV-like
                        var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        var list = new List<Product>();
                        foreach (var line in lines)
                        {
                            // split by pipe but account for escaped pipes
                            var parts = new List<string>();
                            var sb = new System.Text.StringBuilder();
                            bool escape = false;
                            foreach (char c in line)
                            {
                                if (escape)
                                {
                                    sb.Append(c);
                                    escape = false;
                                }
                                else if (c == '\\')
                                {
                                    escape = true;
                                }
                                else if (c == '|')
                                {
                                    parts.Add(sb.ToString());
                                    sb.Clear();
                                }
                                else
                                {
                                    sb.Append(c);
                                }
                            }
                            parts.Add(sb.ToString());

                            if (parts.Count >= 4 && int.TryParse(parts[0], out int id)
                                && double.TryParse(parts[2], out double price)
                                && int.TryParse(parts[3], out int qty))
                            {
                                var name = parts[1];
                                list.Add(new Product(id, name, price, qty));
                            }
                        }
                        Products = list;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"مشكلة في قراية الملف: {ex.Message}");
            }
        }
    }
}