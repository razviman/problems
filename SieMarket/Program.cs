namespace SieMarket
{
    internal class Program
    {
        static void Main(string[] args)
        {   // mock data for testing
           var orders = new List<Order>
            {
                new Order
                {
                    CustomerName = "Andrei",
                    Items = new List<Item>
                    {
                        new Item { Name = "Mouse", Price = 100m, Quantity = 2 },    
                        new Item { Name = "Tastatura", Price = 150m, Quantity = 1 } 
                    } 
                },
                
                new Order
                {
                    CustomerName = "Maria",
                    Items = new List<Item>
                    {
                        new Item { Name = "Monitor", Price = 250m, Quantity = 2 } 
                    } 
                },

                new Order
                {
                    CustomerName = "Ion",
                    Items = new List<Item>
                    {
                        new Item { Name = "Laptop", Price = 1000m, Quantity = 1 }, 
                        new Item { Name = "Mouse", Price = 50m, Quantity = 1 }     
                    } 
                },

                new Order
                {
                    CustomerName = "Andrei", 
                    Items = new List<Item>
                    {
                        new Item { Name = "Telefon", Price = 700m, Quantity = 1 } 
                    } 
                }
            };


            var popularItems = GetPopularItems(orders);
            Console.WriteLine("Most Popular Items Sold:");
            foreach (var item in popularItems)
            {
                Console.WriteLine($"Item: {item.Key} | Quantity Sold: {item.Value} buc.");
            }

            Console.WriteLine("-------------------------------------------------");
            string topSpender = GetTopSpender(orders);
            Console.WriteLine($"The top spender is: {topSpender}");
            
        }


        public static string GetTopSpender(List<Order> orders)
        {
            // 2.3 Find the customer who has spent the most money
            var topSpender = orders.GroupBy(order => order.CustomerName)
                                .Select(group => new 
                                {
                                    CustomerName = group.Key,
                                    TotalSpent = group.Sum(order => order.TotalPrice)
                                })
                                .OrderByDescending(x => x.TotalSpent)
                                .FirstOrDefault();
            return topSpender != null ? topSpender.CustomerName : "No orders found";
        }

        public static Dictionary<string, int> GetPopularItems(List<Order> orders)
        {
            // 2.4 Generate a report of the most popular items sold
            var popularItems = orders.SelectMany(order => order.Items)
                                    .GroupBy(item => item.Name)
                                    .Select(group => new 
                                    {
                                        ItemName = group.Key,
                                        TotalQuantity = group.Sum(item => item.Quantity)
                                    })
                                    .OrderByDescending(x => x.TotalQuantity)
                                    .ToDictionary(x => x.ItemName, x => x.TotalQuantity);
            return popularItems;
        }

    }

    // 2.1 create classes to represent the orders and items in the market
    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } 
        public int Quantity { get; set; }
    }

    public class Order 
    {
        public string CustomerName { get; set; } = string.Empty;
        public List<Item> Items { get; set; } = new List<Item>();
        public decimal TotalPrice 
        {
            get 
            {
                // 2.2 Calculate the total price of the order, applying a discount if applicable
                decimal total = Items.Sum(item => item.Price * item.Quantity);
                if(total > 500)
                {
                    total *= 0.9m; // Apply a 10% discount for orders over $500
                }
                return total;
            }
        }
    }
}