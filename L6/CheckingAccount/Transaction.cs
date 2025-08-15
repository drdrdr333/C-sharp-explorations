using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace CheckingAccount
{
    public class Transaction: IComparable<Transaction>
    {
        private string _description = string.Empty;
        private double _amount = 0;
        public const int descriptionLength = 35;

        public int ID { get; set; }
        public DateTime Date { get; set; }
        public TransactionTypes TransactionType { get; set; }
        public string Description {
            get { return _description; }
            set {
                _description = ValidateString(value, "Description");
            }
        }
        public double Amount {
            get {
                if (TransactionType == TransactionTypes.Credit) {
                    double ret = Math.Abs(_amount);
                    return ret;
                }
                return -Math.Abs(_amount);
            }
            set { 
                _amount = Math.Abs(value);
            }
        }

        public static string Header { get; } = new string($"{"ID",6} {"Date",-10} {"Type",-6} {"Description",-descriptionLength} {"Amount", 12}");

        public static int HeaderLength { get; } = Header.Length;

        public Transaction(int iD, DateTime date, TransactionTypes transactionType, string description, double amount)
        {
            ID = iD;
            Date = date;
            TransactionType = transactionType;
            Description = description;
            Amount = amount;
        }

        public override string ToString()
        {
            return $"{this.ID,6:000} {this.Date,-10:yyyy-MM-dd} {this.TransactionType,-6} {this.Description,-descriptionLength} {this.Amount,12:C}";
        }
        public int CompareTo(Transaction? other) {
            if (other is null) return 1;
            int compare = this.Date.CompareTo(other.Date);
            if (compare == 0) { 
                compare = this.TransactionType.CompareTo(other.TransactionType);
                if (compare == 0) { 
                    compare = this.Amount.CompareTo(other.Amount);
                    if (compare == 0) { 
                        compare = other.Description.CompareTo(this.Description);
                    }
                }
            }
            return compare;
        }

        private static string ValidateString(string value, string propertyName) {
            if (!string.IsNullOrEmpty(value) && value.Length <= descriptionLength && value.Length > 1)
            {
                return value;
            }
            throw new ArgumentNullException("value", $"{propertyName} should not be empty!");
        }
    }

    public class TransactionList : SortedList<Transaction, Transaction>
    {
        public int NextID {
            get {
                if (this.Count == 0) {
                    return 1;
                }
                return this.Values.Max().ID + 1;
            }
        }

        public double Balance
        {
            // can look up your example for lambda as I am not familiar
            // this is not working as expected for some reason - would love
            // help...
            get {
                double sum = this.Values.Sum(x => x.Amount);
                return sum;
            }
        }
        public string ToJson() {
            List<Transaction> transactions = this.Values.ToList();
            var serialize = JsonSerializer.Serialize(transactions, new JsonSerializerOptions { WriteIndented = true });
            return serialize;
        }

        public static TransactionList FromJson(string json) {
            var deserialize = JsonSerializer.Deserialize<List<Transaction>>(json);
            TransactionList transactions = new TransactionList();
            foreach (Transaction t in deserialize) {
                transactions.Add(t, t);
            }
            return transactions;
        }
    }
}
