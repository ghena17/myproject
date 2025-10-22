using System;
using System.Collections.Generic;
using System.Linq;


namespace OOP_F24
{
      // Enum for Order Status
        public enum OrderStatus
        {
            Pending,
            Preparing,
            Ready,
            Delivered,
            Cancelled
        }

        // 2.1. الواجهات (Interfaces)
        // IMenuItem: واجهة تحدد السلوك الأساسي لأي صنف في القائمة.
        public interface IMenuItem
        {
            int Id { get; }
            string Name { get; }
            decimal Price { get; }
            void DisplayItemInfo();
            decimal CalculateCost();
        }

        // 2.2. الفئات المجردة (Abstract Classes)
        // MenuItem: فئة مجردة تمثل صنفًا عامًا في القائمة.
        public abstract class MenuItem : IMenuItem
        {
            private int _id;
            private string _name;
            private decimal _price;

            public int Id
            {
                get { return _id; }
                private set { _id = value; }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public decimal Price
            {
                get { return _price; }
                set { _price = value; }
            }

            public MenuItem(int id, string name, decimal price)
            {
                // Basic validation using Validator static class
                if (!Validator.IsValidId(id))
                    throw new ArgumentException("Item ID must be positive.");
                if (!Validator.IsValidName(name))
                    throw new ArgumentException("Item name cannot be empty.");
                if (!Validator.IsValidPrice(price))
                    throw new ArgumentException("Item price cannot be negative.");

                Id = id;
                Name = name;
                Price = price;
            }

            public virtual void DisplayItemInfo()
            {
                Console.WriteLine($"ID: {Id}, Name: {Name}, Price: {Price:C}");
            }

            public abstract decimal CalculateCost(); // Abstract method
        }

        // 2.3. الفئات الملموسة (Concrete Classes)
        // Dish: ترث من MenuItem. تمثل طبقًا في القائمة.
        public class Dish : MenuItem
        {
            public string Category { get; set; } // e.g., 'Appetizer', 'Main Course'
            public int PreparationTime { get; set; } // in minutes

            public Dish(int id, string name, decimal price, string category, int preparationTime)
                : base(id, name, price)
            {
                if (string.IsNullOrWhiteSpace(category))
                    throw new ArgumentException("Dish category cannot be empty.");
                if (preparationTime < 0)
                    throw new ArgumentException("Preparation time cannot be negative.");

                Category = category;
                PreparationTime = preparationTime;
            }

            public override decimal CalculateCost()
            {
                // For simplicity, let's say a dish might have an additional cost based on preparation time
                // This can be expanded to include ingredients cost, etc.
                return Price + (PreparationTime * 0.5m); // 0.5 currency unit per minute of prep
            }

            public new void DisplayItemInfo()
            {
                base.DisplayItemInfo();
                Console.WriteLine($"  Category: {Category}, Preparation Time: {PreparationTime} mins");
            }
        }

        // Drink: ترث من MenuItem. تمثل مشروبًا في القائمة.
        public class Drink : MenuItem
        {
            public int SizeML { get; set; }
            public bool IsAlcoholic { get; set; }

            public Drink(int id, string name, decimal price, int sizeML, bool isAlcoholic)
                : base(id, name, price)
            {
                if (sizeML <= 0)
                    throw new ArgumentException("Drink size must be positive.");

                SizeML = sizeML;
                IsAlcoholic = isAlcoholic;
            }

            public override decimal CalculateCost()
            {
                // Alcoholic drinks might have a higher cost/tax
                return Price + (IsAlcoholic ? Price * 0.2m : 0);
            }

            public new void DisplayItemInfo()
            {
                base.DisplayItemInfo();
                Console.WriteLine($"  Size: {SizeML}ml, Alcoholic: {IsAlcoholic}");
            }
        }

        // EventArgs classes for events
        public class MenuItemAddedEventArgs : EventArgs
        {
            public IMenuItem AddedItem { get; }
            public MenuItemAddedEventArgs(IMenuItem addedItem) { AddedItem = addedItem; }
        }

        public class MenuItemRemovedEventArgs : EventArgs
        {
            public int RemovedItemId { get; }
            public MenuItemRemovedEventArgs(int removedItemId) { RemovedItemId = removedItemId; }
        }

        public class OrderStatusChangedEventArgs : EventArgs
        {
            public int OrderId { get; }
            public OrderStatus OldStatus { get; }
            public OrderStatus NewStatus { get; }
            public OrderStatusChangedEventArgs(int orderId, OrderStatus oldStatus, OrderStatus newStatus)
            {
                OrderId = orderId;
                OldStatus = oldStatus;
                NewStatus = newStatus;
            }
        }

        // Delegates for events
        public delegate void MenuItemEventHandler(object sender, MenuItemAddedEventArgs e);
        public delegate void MenuItemRemovedEventHandler(object sender, MenuItemRemovedEventArgs e);
        public delegate void OrderStatusEventHandler(object sender, OrderStatusChangedEventArgs e);

        // Menu: فئة لإدارة قائمة الطعام بأكملها.
        public class Menu
        {
            public List<IMenuItem> Items { get; private set; }

            public event MenuItemEventHandler MenuItemAdded;
            public event MenuItemRemovedEventHandler MenuItemRemoved;

            public Menu()
            {
                Items = new List<IMenuItem>();
            }

            public void AddItem(IMenuItem item)
            {
                if (Items.Any(i => i.Id == item.Id))
                    throw new ArgumentException($"Item with ID {item.Id} already exists.");
                Items.Add(item);
                OnMenuItemAdded(item);
                Console.WriteLine($"Menu: Added item '{item.Name}'.");
            }

            public void RemoveItem(int itemId)
            {
                var itemToRemove = Items.FirstOrDefault(i => i.Id == itemId);
                if (itemToRemove == null)
                    throw new ArgumentException($"Item with ID {itemId} not found.");
                Items.Remove(itemToRemove);
                OnMenuItemRemoved(itemId);
                Console.WriteLine($"Menu: Removed item '{itemToRemove.Name}'.");
            }

            public IMenuItem GetItem(int itemId)
            {
                return Items.FirstOrDefault(i => i.Id == itemId);
            }

            public void DisplayFullMenu()
            {
                Console.WriteLine("\n--- Restaurant Menu ---");
                foreach (var item in Items)
                {
                    item.DisplayItemInfo();
                }
                Console.WriteLine("-----------------------");
            }

            protected virtual void OnMenuItemAdded(IMenuItem item)
            {
                MenuItemAdded?.Invoke(this, new MenuItemAddedEventArgs(item));
            }

            protected virtual void OnMenuItemRemoved(int itemId)
            {
                MenuItemRemoved?.Invoke(this, new MenuItemRemovedEventArgs(itemId));
            }
        }

        // Order: فئة لتمثيل طلب زبون.
        public class Order
        {
            private int _orderId;
            public int OrderId
            {
                get { return _orderId; }
                private set { _orderId = value; }
            }
            public List<IMenuItem> OrderedItems { get; private set; }
            public DateTime OrderDate { get; private set; }
            private OrderStatus _status;
            public OrderStatus Status
            {
                get { return _status; }
                private set { _status = value; }
            }

            public event OrderStatusEventHandler OrderStatusChanged;

            public Order(int orderId)
            {
                if (!Validator.IsValidId(orderId))
                    throw new ArgumentException("Order ID must be positive.");

                OrderId = orderId;
                OrderedItems = new List<IMenuItem>();
                OrderDate = DateTime.Now;
                Status = OrderStatus.Pending;
            }

            public void AddItem(IMenuItem item)
            {
                OrderedItems.Add(item);
                Console.WriteLine($"Order {OrderId}: Added '{item.Name}'.");
            }

            public void RemoveItem(int itemId)
            {
                var itemToRemove = OrderedItems.FirstOrDefault(i => i.Id == itemId);
                if (itemToRemove != null)
                {
                    OrderedItems.Remove(itemToRemove);
                    Console.WriteLine($"Order {OrderId}: Removed '{itemToRemove.Name}'.");
                }
                else
                {
                    Console.WriteLine($"Order {OrderId}: Item with ID {itemId} not found in order.");
                }
            }

            public decimal CalculateTotal()
            {
                return OrderedItems.Sum(item => item.Price);
            }

            public void UpdateStatus(OrderStatus newStatus)
            {
                if (newStatus == Status)
                    return; // No change

                OrderStatus oldStatus = Status;
                Status = newStatus;
                OnOrderStatusChanged(oldStatus, newStatus);
                Console.WriteLine($"Order {OrderId}: Status changed from {oldStatus} to {newStatus}.");
            }

            public void DisplayOrderDetails()
            {
                Console.WriteLine($"\n--- Order Details (ID: {OrderId}) ---");
                Console.WriteLine($"  Date: {OrderDate}");
                Console.WriteLine($"  Status: {Status}");
                Console.WriteLine("  Items:");
                foreach (var item in OrderedItems)
                {
                    Console.WriteLine($"    - {item.Name} ({item.Price:C})");
                }
                Console.WriteLine($"  Total: {CalculateTotal():C}");
                Console.WriteLine("----------------------------------");
            }

            protected virtual void OnOrderStatusChanged(OrderStatus oldStatus, OrderStatus newStatus)
            {
                OrderStatusChanged?.Invoke(this, new OrderStatusChangedEventArgs(OrderId, oldStatus, newStatus));
            }
        }

        // Restaurant: الفئة الرئيسية التي تدير المطعم، تحتوي على Menu وتدير Orders.
        public class Restaurant
        {
            public Menu RestaurantMenu { get; private set; }
            public List<Order> CurrentOrders { get; private set; }
            private int _nextOrderId = 1;

            public Restaurant()
            {
                RestaurantMenu = new Menu();
                CurrentOrders = new List<Order>();
                // Subscribe to menu events (optional, for demonstration)
                RestaurantMenu.MenuItemAdded += Restaurant_MenuItemAdded;
                RestaurantMenu.MenuItemRemoved += Restaurant_MenuItemRemoved;
            }

            public Order PlaceNewOrder()
            {
                Order newOrder = new Order(_nextOrderId++);
                CurrentOrders.Add(newOrder);
                // Subscribe to order status changes
                newOrder.OrderStatusChanged += Order_OrderStatusChanged;
                Console.WriteLine($"Restaurant: New order placed with ID {newOrder.OrderId}.");
                return newOrder;
            }

            public void ProcessOrder(int orderId, OrderStatus newStatus)
            {
                var order = CurrentOrders.FirstOrDefault(o => o.OrderId == orderId);
                if (order != null)
                {
                    order.UpdateStatus(newStatus);
                }
                else
                {
                    Console.WriteLine($"Restaurant: Order with ID {orderId} not found.");
                }
            }

            public void DisplayAllOrders()
            {
                Console.WriteLine("\n--- All Current Orders ---");
                if (!CurrentOrders.Any())
                {
                    Console.WriteLine("No orders currently.");
                    return;
                }
                foreach (var order in CurrentOrders)
                {
                    order.DisplayOrderDetails();
                }
                Console.WriteLine("--------------------------");
            }

            // Event handlers for Menu events
            private void Restaurant_MenuItemAdded(object sender, MenuItemAddedEventArgs e)
            {
                Console.WriteLine($"[Restaurant Event] New item '{e.AddedItem.Name}' added to menu.");
            }

            private void Restaurant_MenuItemRemoved(object sender, MenuItemRemovedEventArgs e)
            {
                Console.WriteLine($"[Restaurant Event] Item with ID {e.RemovedItemId} removed from menu.");
            }

            // Event handler for Order events
            private void Order_OrderStatusChanged(object sender, OrderStatusChangedEventArgs e)
            {
                Console.WriteLine($"[Restaurant Event] Order {e.OrderId} status changed from {e.OldStatus} to {e.NewStatus}.");
            }
        }

        // 2.4. فئات المساعدة (Helper Classes)
        // Validator: فئة ثابتة للتحقق من صحة البيانات.
        public static class Validator
        {
            public static bool IsValidId(int id)
            {
                return id > 0;
            }

            public static bool IsValidName(string name)
            {
                return !string.IsNullOrWhiteSpace(name) && name.Length > 2;
            }

            public static bool IsValidPrice(decimal price)
            {
                return price >= 0;
            }

            public static bool IsValidQuantity(int quantity)
            {
                return quantity > 0;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Starting Restaurant Menu Management System Demo...");

                // Initialize Restaurant
                Restaurant myRestaurant = new Restaurant();

                // --- Demonstrate Abstraction, Encapsulation, Inheritance, and Polymorphism ---

                // Add menu items (Dish and Drink inherit from MenuItem)
                try
                {
                    Dish burger = new Dish(1, "Classic Burger", 12.50m, "Main Course", 15);
                    myRestaurant.RestaurantMenu.AddItem(burger);

                    Drink cola = new Drink(2, "Coca-Cola", 2.00m, 330, false);
                    myRestaurant.RestaurantMenu.AddItem(cola);

                    Dish salad = new Dish(3, "Garden Salad", 8.00m, "Appetizer", 10);
                    myRestaurant.RestaurantMenu.AddItem(salad);

                    Drink limon = new Drink(4, "Limon", 25.00m, 750, true);
                    myRestaurant.RestaurantMenu.AddItem(limon);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error adding menu item: {ex.Message}");
                }

                // Display full menu (Polymorphism in action via IMenuItem)
                myRestaurant.RestaurantMenu.DisplayFullMenu();

                // Place an order
                Order customerOrder1 = myRestaurant.PlaceNewOrder();
                customerOrder1.AddItem(myRestaurant.RestaurantMenu.GetItem(4)); // Limon
                customerOrder1.AddItem(myRestaurant.RestaurantMenu.GetItem(2)); // Cola
                customerOrder1.AddItem(myRestaurant.RestaurantMenu.GetItem(2)); // Another Cola

                // Display order details and total
                customerOrder1.DisplayOrderDetails();
                Console.WriteLine($"Total cost of order {customerOrder1.OrderId}: {customerOrder1.CalculateTotal():C}");

                // Process order (demonstrates event handling)
                myRestaurant.ProcessOrder(customerOrder1.OrderId, OrderStatus.Preparing);
                myRestaurant.ProcessOrder(customerOrder1.OrderId, OrderStatus.Ready);

                // Place another order
                Order customerOrder2 = myRestaurant.PlaceNewOrder();
                customerOrder2.AddItem(myRestaurant.RestaurantMenu.GetItem(3)); // Salad
                customerOrder2.AddItem(myRestaurant.RestaurantMenu.GetItem(4)); // Limon
                customerOrder2.UpdateStatus(OrderStatus.Delivered);

                // Display all current orders
                myRestaurant.DisplayAllOrders();

                // Demonstrate encapsulation (Id is private set)
                // Demonstrate Validator static class
                Console.WriteLine($"Is 'Pizza' a valid name? {Validator.IsValidName("Pizza")}");
                Console.WriteLine($"Is '' a valid name? {Validator.IsValidName("")}");

                Console.WriteLine("\nDemo Complete.");
            }

            // Event handlers are now encapsulated within the Restaurant class for better design
            // The Main method subscribes to events from the Restaurant instance
        }
    }


