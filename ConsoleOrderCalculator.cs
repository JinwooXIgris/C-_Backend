class ConsoleOrderCalculator
{
    static void Main()
    {
        // Variables declaration
        decimal itemPrice;
        int quantity;
        decimal discountPercent = 8.50;
        decimal taxRate = 14.50;
        decimal subtotal;  // Before tax and discount
        decimal finalTotal;

        // Using a list of tuples for the items and their prices
        var inventory = new List<(string Name, decimal itemPrice)>
        {
            ("Claw Hammer", 14.99m),
            ("Cordless Drill", 79.50m),
            ("Tape", 11.25m),
            ("Screwdriver", 18.75m),
            ("Wrench", 16.40m)
            ("Pliers", 12.99m),
            ("Screws", 7.49m),
            ("Wood Glue", 6.85m),
            ("Sandpaper", 9.50m),
            ("Safety Glasses", 5.99m),
            ("Work Gloves", 19.50m)

        };

        while (true)
        {
            Console.Write("Enter ")
        }
    }
}