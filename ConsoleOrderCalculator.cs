using System.ComponentModel;

class ConsoleOrderCalculator
{
    static void Main()
    {
        // Variables declaration
        decimal itemPrice;
        int quantity = 0;
        decimal discountPercent = 8.50m;
        decimal taxRate = 14.50m;
        decimal subtotal;  // Before tax and discount
        decimal finalTotal;

        // Using a list of tuples for the items and their prices
        var inventory = new List<(string Name, decimal itemPrice)>
        {
            ("Claw Hammer", 14.99m),
            ("Cordless Drill", 79.50m),
            ("Tape", 11.25m),
            ("Screwdriver", 18.75m),
            ("Wrench", 16.40m),
            ("Pliers", 12.99m),
            ("Screws", 7.49m),
            ("Wood Glue", 6.85m),
            ("Sandpaper", 9.50m),
            ("Safety Glasses", 5.99m),
            ("Work Gloves", 19.50m)

        };

        // List to store the user's selected item
        var cart = new List<(string Name, decimal itemPrice, int quantity)>();

        // Menu for the user
        Console.WriteLine("  Hardware Inventory Store  ");
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"|{i + 1}. {inventory[i].Name} | ${inventory[i].itemPrice:F2}|");

        }

        // While loop for requesting user inputs
        while (true)
        {
            Console.WriteLine("What action do you want to take? [A]dd item, [R]emove item, or [D]one");
            string input = Console.ReadLine()?.Trim().ToUpper();

            if (input == "D")
            {
                Console.WriteLine("Thank you for your patronage. Your receipt details are below");
                Console.WriteLine("              HARDWARE STORE RECEIPT                ");
                
                // Header row: Item (left 20), Qty (right 6), Price (right 10), Total (right 12)
                Console.WriteLine("{0,-20} {1,6} {2,10} {3,12}", "Item", "Qty", "Price", "Total");
                Console.WriteLine("----------------------------------------------------");

                // Loop to calculate the subtotal
                subtotal = 0m;

                foreach (var item in cart)
                {
                    // Line by line (Tuple by tuple)
                    decimal lineTotal = item.itemPrice * item.quantity;
                    subtotal += lineTotal;

                    // Data rows matching the exact column widths above
                    Console.WriteLine("{0,-20} {1,6} {2,10:C2} {3,12:C2}",
                        item.Name,
                        item.quantity,
                        item.itemPrice,
                        lineTotal);
                }

                // Dealing with the discount
                decimal discountAmount = subtotal * (discountPercent / 100m);
decimal         discountSubTotal = subtotal - discountAmount;
               
                // Tax rate and final amount
                decimal taxAmount = discountSubTotal * (taxRate / 100m);
                finalTotal = discountSubTotal + taxAmount;
               
                Console.WriteLine("----------------------------------------------------");
                // Summary rows: Label takes 38 chars (20+1+6+1+10), Amount takes right-aligned 12 chars
                Console.WriteLine("{0,-38} {1,12:C2}", "Subtotal:", subtotal);
                Console.WriteLine("{0,-38} {1,12:C2}", $"Discount ({discountPercent}%):", -discountAmount);
                Console.WriteLine("{0,-38} {1,12:C2}", $"Tax ({taxRate}%):", taxAmount);
                Console.WriteLine("====================================================");
                Console.WriteLine("{0,-38} {1,12:C2}", "FINAL TOTAL:", finalTotal);
                Console.WriteLine("====================================================");

                break;
                
            } else if (input == "A")
            {
                Console.Write("What's the item number? ");
                if (!int.TryParse(Console.ReadLine(), out int productNo) || productNo < 1 || productNo > inventory.Count)
                {
                    Console.WriteLine("That's not a valid number. Try again"); 
                    continue; 
                }

                Console.Write("How many are you purchasing? ");
                if (!int.TryParse(Console.ReadLine(), out int addedQty) || addedQty < 1)
                {
                    Console.WriteLine("That's not a valid number. Try again");  
                    continue;
                }
                
                // Convert users pick to the actual index of the item
                int itemNo = productNo - 1;
                // Item selected
                var selectedItem = inventory[itemNo];
                int index = cart.FindIndex(item => item.Name == selectedItem.Name);
                if (index != -1)
                {
                    // Item exists, increment the quantity 
                    cart[index] = (selectedItem.Name, selectedItem.itemPrice, cart[index].quantity + addedQty);
                } else
                {
                    cart.Add((selectedItem.Name, selectedItem.itemPrice, addedQty));

                }

            } else if (input == "R")
            {
                if (cart.Count == 0 )
                {
                    Console.WriteLine("Cart is empty");
                    continue;
                }
                Console.WriteLine("  Cart items details  ");

                for (int i = 0; i < cart.Count; i++)
                {
                    Console.WriteLine($"|{i + 1}. {cart[i].Name} (Qty: {cart[i].quantity}) | ${cart[i].itemPrice:F2}|");

                }

                Console.Write("Which item number do you wish to remove? ");
                if (!int.TryParse(Console.ReadLine(), out int cartNo) || cartNo < 1 || cartNo > cart.Count)
                {
                    Console.WriteLine("That's not a valid number. Try again");
                    continue;  
                }
                
                // Convert to actual index
                int cartIndex = cartNo - 1;
                // Item selected for removal
                var currentItem = cart[cartIndex];
                Console.Write("How many do you want to remove? ");
                if (!int.TryParse(Console.ReadLine(), out int removeQty) || removeQty < 1)
                {
                    Console.WriteLine("That's not a valid number. Try again"); 
                    continue; 
                }

                if (removeQty >= currentItem.quantity)
                {
                    cart.RemoveAt(cartIndex);
                } else
                {
                    cart[cartIndex] = (currentItem.Name, currentItem.itemPrice, currentItem.quantity - removeQty);
                }

            } else
            {
                Console.WriteLine("Invalid input. Acceptable inputs are: A, a, D, d, R, r. Try again.");
            }
            
        }
    }
}