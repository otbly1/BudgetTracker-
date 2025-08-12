using System;
using System.Collections.Generic;//Contains collection types like List<>, Dictionary<>, HashSet<>.
using System.Globalization;// Provides culture-specific information (date formats, currency formats).
using System.IO;//Provides types for working with files and directories.//To save and load transactions from a file (JSON or CSV).
using System.Linq;//for filtering, grouping, etc.Why it’s used here:To filter transactions by date or category (Where, Sum, GroupBy).
using System.Text.Json;//To convert transactions into JSON to save in a file, and read them back on startup.

class Transaction
{
    //Why use get; set; instead of just a public variable?
    /*Encapsulation → In the future, you can add logic inside get or set (like validation) without changing how you use it.

    Consistency → Properties are the standard way to expose data in C#, especially for classes.

    Serialization support → JSON, XML, databases, etc., work better with properties than raw public fields.

    Control → You can make them read-only or write-only:
        public string Name { get; } // read-only
        public int Age { private get; set; } // write-only outside class

    */


    public string Description { get; set; }
    //get → Runs when you read the property value.//Example:Console.WriteLine(transaction.Description);
    //set → Runs when you assign a value to the property.//Example:transaction.Description = "Buy groceries";
    public decimal Amount { get; set; }           // positive income, negative expense
    public string Category { get; set; }
    public DateTime Date { get; set; }



    //Without get; set; (manual backing fields)
    /*class Transaction
{
    private string description;
    private decimal amount;
    private string category;
    private DateTime date;

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string value)
    {
        description = value;
    }

    public decimal GetAmount()
    {
        return amount;
    }

    public void SetAmount(decimal value)
    {
        amount = value;
    }

    public string GetCategory()
    {
        return category;
    }

    public void SetCategory(string value)
    {
        category = value;
    }

    public DateTime GetDate()
    {
        return date;
    }

    public void SetDate(DateTime value)
    {
        date = value;
    }
}
*/
}

class Program
{
    const string DataFile = "transactions.json";  // System.IO: filename for file operations
    static List<Transaction> transactions = new List<Transaction>(); // System.Collections.Generic: A list that holds all transaction objects in memory.

    static void Main()
    {
        Load();    // Loads data from file (System.IO, System.Text.Json)
        Run();     // Runs main menu loop
        Save();    // Saves data to file (System.IO, System.Text.Json)
    }

    static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Budget Tracker ===");
            Console.WriteLine("1. Add transaction");
            Console.WriteLine("2. View transactions");
            Console.WriteLine("3. Monthly summary");
            Console.WriteLine("4. Save now");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddTransaction(); break;          
                case "2": ViewMenu(); break;
                case "3": MonthlySummaryMenu(); break;
                case "4": Save(); Console.WriteLine("Saved."); break;
                case "5": Save(); return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    static void AddTransaction()
    {
        Console.Write("Description: ");                     
        string desc = Console.ReadLine()?.Trim() ?? "";//Read what the user types, trim extra spaces, and if it’s null, store an empty string instead.     

        decimal amount = GetDecimalInput("Amount (use negative for expenses, positive for income): ");
        // System.Globalization: parse decimal with invariant culture

        Console.Write("Category (e.g. Food, Rent, Salary): ");
        string category = Console.ReadLine()?.Trim() ?? "";  

        DateTime date = GetDateInput("Date (yyyy-MM-dd) (press Enter for today): ", allowEmpty: true);
        // System.Globalization: parse date with exact format
        if (date == default) date = DateTime.Today;          

        var t = new Transaction { Description = desc, Amount = amount, Category = category, Date = date };////////////
        transactions.Add(t);                                  
        Console.WriteLine("Transaction added.");             
    }

    static void ViewMenu()
    {
        Console.WriteLine("\n-- View Transactions --");
        Console.WriteLine("1. View all");
        Console.WriteLine("2. Filter by category");
        Console.WriteLine("3. Filter by date (single day)");
        Console.WriteLine("4. Filter by date range");
        Console.Write("Choose: ");
        var c = Console.ReadLine();                           

        IEnumerable<Transaction> result = transactions.OrderBy(t => t.Date); //Take all the transactions, sort them by date (earliest to latest), and store that sorted list in result so you can loop through it.
        // System.Linq: Order transactions by Date ascending

        switch (c)
        {
            case "1":
                break;
            case "2":
                Console.Write("Enter category (exact match): ");
                string cat = Console.ReadLine()?.Trim() ?? ""; 
                // System.Linq: filter by category (case-insensitive)
                result = result.Where(t => string.Equals(t.Category, cat, StringComparison.OrdinalIgnoreCase));//result.Where(...) keeps only transactions where t.Category equals the user’s input, ignoring uppercase/lowercase (StringComparison.OrdinalIgnoreCase).
                break;
            case "3":
                var d = GetDateInput("Enter date (yyyy-MM-dd): ");
                // System.Linq: filter by single date
                result = result.Where(t => t.Date.Date == d.Date);
                break;
            case "4":
                var from = GetDateInput("From date (yyyy-MM-dd): ");
                var to = GetDateInput("To date (yyyy-MM-dd): ");
                if (to < from)
                {
                    Console.WriteLine("To-date is before from-date. Swapping.");
                    var tmp = from; from = to; to = tmp;
                }
                // System.Linq: filter by date range
                result = result.Where(t => t.Date.Date >= from.Date && t.Date.Date <= to.Date);
                break;
            default:
                Console.WriteLine("Invalid option."); return;
        }

        PrintTransactions(result.ToList());   
    }

    static void MonthlySummaryMenu()
    {
        Console.WriteLine("\n-- Monthly Summary --");
        int year = GetIntInput("Year (e.g. 2025): ", DateTime.Today.Year);
        int month = GetIntInput("Month (1-12): ", DateTime.Today.Month, 1, 12);
        // System: get user input and defaults

        var monthly = transactions.Where(t => t.Date.Year == year && t.Date.Month == month).ToList();
        // System.Linq: filter by month and year

        decimal income = monthly.Where(t => t.Amount > 0).Sum(t => t.Amount);
        // System.Linq: sum of positive amounts
        decimal expenses = monthly.Where(t => t.Amount < 0).Sum(t => t.Amount);
        // System.Linq: sum of negative amounts
        decimal net = income + expenses;      

        Console.WriteLine($"\nSummary for {CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)} {year}:");
        // System.Globalization: get month name for current culture

        Console.WriteLine($"Total income  : {income:C}");       
        Console.WriteLine($"Total expenses: {Math.Abs(expenses):C}");
        Console.WriteLine($"Net balance   : {net:C}");
        Console.WriteLine("\nTransactions in this month:");
        PrintTransactions(monthly.OrderBy(t => t.Date).ToList());  
    }

    static void PrintTransactions(List<Transaction> list)//Displays a  table of all transactions with columns for number, date, category, description, and amount.
    {
        if (list.Count == 0)
        {
            Console.WriteLine("(no transactions)");  
            return;
        }

        Console.WriteLine();
        Console.WriteLine("{0,-4} {1,-10} {2,-10} {3,-40} {4,12}", "No.", "Date", "Category", "Description", "Amount");
        Console.WriteLine(new string('-', 80));    

        int i = 1;
        foreach (var t in list)
        {
            Console.WriteLine("{0,-4} {1,-10} {2,-10} {3,-40} {4,12}",
                i,
                t.Date.ToString("yyyy-MM-dd"),       
                Truncate(t.Category ?? "", 10),      
                Truncate(t.Description ?? "", 40),
                t.Amount.ToString("C"));             
            i++;
        }
    }

    static string Truncate(string s, int max)//Shortens a string to a maximum length and adds "..." if it’s too long.//If category = "Transportation Costs", max = 10 → becomes "Transpo...".
    {
        if (string.IsNullOrEmpty(s)) return "";  
        return s.Length <= max ? s : s.Substring(0, max - 3) + "...";  
    }

    static decimal GetDecimalInput(string prompt)//Safely gets a decimal number from the user (positive or negative).
    {
        while (true)
        {
            Console.Write(prompt);                   
            var s = Console.ReadLine();
            if (decimal.TryParse(s, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v))
                return v;
            Console.WriteLine("Invalid number. Try again.");
        }
    }

    static DateTime GetDateInput(string prompt, bool allowEmpty = false)//Gets a date from the user in "yyyy-MM-dd" format (e.g., 2025-08-10).
    {
        while (true)
        {
            Console.Write(prompt);                   
            var s = Console.ReadLine();
            if (allowEmpty && string.IsNullOrWhiteSpace(s)) return default; 
            if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Console.WriteLine("Invalid date. Use format yyyy-MM-dd (e.g. 2025-08-10).");
        }
    }

    static int GetIntInput(string prompt, int defaultValue = 0, int min = int.MinValue, int max = int.MaxValue)//Gets an integer input from the user with optional default value and min/max limits.
    {
        while (true)
        {
            Console.Write(prompt);                   
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;   
            if (int.TryParse(s, out var v) && v >= min && v <= max) return v; 
            Console.WriteLine("Invalid number. Try again.");
        }
    }

    static void Save()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(transactions, options);
            File.WriteAllText(DataFile, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to save: " + ex.Message);
        }
    }

    static void Load()
    {
        try
        {
            if (!File.Exists(DataFile)) return;
            string json = File.ReadAllText(DataFile);
            var loaded = JsonSerializer.Deserialize<List<Transaction>>(json);
            if (loaded != null) transactions = loaded;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to load data: " + ex.Message);
        }
    }
}

/*
Budget Tracker Console App in C#

Core Features
  - Add Transactions//This is about recording each money movement (either you earn money or spend it).
    - Each transaction has:
      - Description// A short text explaining what it was for.//Example: "Bought groceries"
      - Amount (positive for income, negative for expense)
      - Category (e.g., Food, Rent, Salary)
      - Date//The day the transaction happened 

  - View Transactions//see all the transactions you’ve added.
    - Display all transactions in a table format.// rows and columns showing Description, Amount, Category, and Date.
    - Option to filter by category or date.//Show only certain transactions by category or date

  - Monthly Summary//a quick report of how much money came in, went out, and what’s left.
    - Total income//Add up all positive amounts.
    - Total expenses//Add up all negative amounts.
    - Net balance//Income minus Expenses.
/*Example:
Income: 5000
Expenses: 1500
Net Balance: 3500
/*

  - Save & Load Data//We don’t want to lose the transactions when we close the app//Save data → Store all transactions in a file so they’re not lost.Load data → When the program starts, it reads the file and restores the data.
    - Use JSON or CSV to persist data between sessions.//They suggest JSON or CSV format:CSV = Comma Separated Values → like Excel tables but plain text.JSON = JavaScript Object Notation → structured data format that’s easy for programs to read.
    - Load transactions on startup.// automatically read the saved data file (JSON or CSV) and put all the old transactions into memory so you can see them right away 
*/

