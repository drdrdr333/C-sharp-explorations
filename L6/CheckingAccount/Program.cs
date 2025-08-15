// See https://aka.ms/new-console-template for more information
using CheckingAccount;
using CoreUtilities;
using Microsoft.Extensions.Configuration;

//string s = new string("Hell0");





//string test = tlist.ToJson();



namespace Application
{
    class Program
    {
        static void Main(string[] args)
        {
            // CONFIGRUATION SETUP
            string fullPath = Path.Combine("C:\\test\\", "checking.txt");
            IConfigurationRoot config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var appSettings = config.GetSection("appSettings").Get<AppSettings>();
            var list = LoadFile(fullPath);

            if (list.Count == 0)
            {
                Console.WriteLine("Loaded appsettings.json");
                Console.WriteLine($"File location: {fullPath}");
                Console.WriteLine("New Account");
            }
            else {
                Console.WriteLine("Loaded appsettings.json");
                Console.WriteLine($"File location: {fullPath}");
                Console.WriteLine($"File loaded with {list.Count} records, current balance {list.Balance}");
            }

            // START OF MAIN MENU METHODS
            MenuChoices choice = MenuChoices.Quit;

            do {
                choice = ConsoleHelpers.ReadEnum<MenuChoices>("\nMenu Options:");
                switch (choice) {
                    case MenuChoices.Quit:
                        choice = MenuChoices.Quit;
                        break;
                    case MenuChoices.AddTransaction:
                        choice = MenuChoices.AddTransaction;
                        Transaction t = CreateTransaction(list.NextID);
                        list.Add(t, t);
                        break;
                    case MenuChoices.DisplayList:
                        choice = MenuChoices.DisplayList;
                        DisplayList(list);
                        break;
                    case MenuChoices.Saved:
                        choice = MenuChoices.Saved;
                        SaveFile(list, "checking.txt");
                        break;
                }

            } while (choice != MenuChoices.Quit);

            TransactionList LoadFile(string fullPath)
                {
                    TransactionList t = new TransactionList();
                    if (File.Exists(fullPath))
                    {
                        try
                        {
                            string input = null;
                            using StreamReader reader = new StreamReader(fullPath);
                            while(!reader.EndOfStream)
                            {
                                input += reader.ReadLine();
                            }
                            reader.Dispose();
                            reader.Close();
                            t = TransactionList.FromJson(input);
                            if (t != null)
                            {
                                return t;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    return t;
                }

            void SaveFile(TransactionList list, string filename)
            {
                try
                {
                    string fullPath = Path.Combine("C:\\test\\", filename);
                    string jsonString = list.ToJson();
                    using StreamWriter writer = new StreamWriter(fullPath);
                    writer.WriteLine(jsonString);
                    writer.Dispose();
                    writer.Close();
                    Console.Write($"File successfully written to {fullPath}...");
                }
                catch (Exception ex) { 
                    Console.WriteLine(ex.Message);
                }
            }

            Transaction CreateTransaction(int id) {
                Console.WriteLine($"Enter Details for Transaction #{id}");
                ConsoleHelpers.WriteBorder();
                TransactionTypes selection = ConsoleHelpers.ReadEnum<TransactionTypes>("Enter transaction type: ");
                DateTime dateSelect = ConsoleHelpers.ReadDate("Date of transaction: ", DateTime.MinValue, DateTime.Now);
                string description = ConsoleHelpers.ReadString("Description: ", 0, Transaction.descriptionLength);
                double amt = ConsoleHelpers.ReadNumber("Amount: ", Double.MinValue, Double.MaxValue);
                Transaction t = new Transaction(id, dateSelect, selection, description, amt);
                return t;
            }

            void DisplayList(TransactionList list) {
                ConsoleHelpers.WriteBorder();
                Console.WriteLine();
                Console.WriteLine(Transaction.Header + "\tBalance  OD");
                ConsoleHelpers.WriteBorder();
                for(int indx = 0; indx < list.Count; indx++) { 
                    if (list.Values[indx].TransactionType == TransactionTypes.Credit)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{list.Values[indx].ToString()}\t{list.Balance:C}");
                        Console.ResetColor();
                    }
                    if (list.Values[indx].TransactionType == TransactionTypes.Debit && list.Balance < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{list.Values[indx].ToString()}\t{list.Balance:C} **");
                        Console.ResetColor();
                    }
                    else {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{list.Values[indx].ToString()}\t{list.Balance:C} ");
                        Console.ResetColor();
                    }
                    
                }
            }
        }
    }
}