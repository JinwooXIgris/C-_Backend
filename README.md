# Console Order Calculator

## Introduction

A command-line hardware store ordering system built in C#. Users can browse a numbered catalog of tools, add items to a shopping cart with quantities, remove items partially or completely, and check out with an itemized receipt that applies a percentage discount and tax.

The goal of this project was to practice core C# fundamentals—typed variables, collections of tuples, loops, input validation, and formatted output—by building a complete interactive program rather than isolated exercises.

## Features

- **Storefront catalog** — Displays inventory as a numbered list starting at 1, with formatted prices, so users can select tools by number instead of typing full names.
- **Interactive command loop** — Supports `[A]dd`, `[R]emove`, and `[D]one`, case-insensitive.
- **Cart management** — Tracks selected items and quantities independently from store inventory.
- **Duplicate merging** — Adding an item already in the cart increments its quantity instead of creating a duplicate entry.
- **Partial or full removal** — Remove any quantity; if the removal meets or exceeds the current count, the entry is removed entirely.
- **Input validation** — Rejects invalid commands with a clear message showing acceptable inputs, and rejects negative quantities for both adding and removing.
- **Checkout & receipt** — Computes line totals, subtotal, discount percentage, and post-discount tax, then prints an aligned tabular receipt.

## How to Run

**Prerequisites:** [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.

1. Clone the repository:
   ```bash
   git clone git@github.com:JinwooXIgris/ConsoleOrderCalculator.git
   cd ConsoleOrderCalculator
Run the program:

bash
dotnet run ConsoleOrderCalculator.cs
Follow the on-screen prompts to add items, remove items, and generate your receipt.

Example Output
Below is an example session showing catalog browsing, adding items, partially removing an item from the cart, and generating the final formatted receipt:

![Console Order Calculator example output](./screenshots/example-output.png)


Skills Demonstrated
By completing this project, I practiced and demonstrated:

Data types and variables — Declaring typed variables for prices, quantities, discount rate, and tax rate.

Tuples and lists — Representing inventory and cart entries as (Name, Price, Quantity) tuples in List collections.

Loops and control flow — Using a for loop to render the numbered catalog and a while loop for the interactive command session.

Input handling and validation — Using int.TryParse, case-insensitive command matching, and explicit rejection of invalid or negative inputs with helpful error messages.

List manipulation — Using FindIndex to detect duplicates and RemoveAt to delete fully removed entries.

Arithmetic logic — Computing line totals, subtotal, percentage discount, and tax applied after the discount.

Formatted output — Producing an aligned tabular receipt with composite column formatting.

Git workflow — Committing incrementally with structured subject-and-body commit messages.

Debugging and UX refinement — Identifying and fixing edge cases such as negative quantities and prompts where user input collided with the prompt text.

Self-Reflection
What went well: Getting the core cart loop and checkout math working, and structuring the inventory with tuples so items and prices stay paired and easy to iterate over.

What was harder than expected: Catching edge cases in input validation. Negative quantities were initially accepted during purchasing and removal, which produced corrupted cart counts and nonsensical negative totals on the receipt. Fixing the prompt/newline display was also a small but noticeable readability improvement.

What I'd do differently next time: Plan validation rules earlier, before wiring up the cart logic, and split large feature commits into smaller ones so each change is easier to trace and revert.

What I want to learn next: Persisting inventory and orders to a file or database, and structuring the code into separate classes/methods rather than keeping the logic in a single top-level flow.

Acknowledgments
Built as part of my C# backend learning path.