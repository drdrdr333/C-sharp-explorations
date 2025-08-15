namespace CheckingAccount;

public enum MenuChoices { 
    Quit = 0,
    AddTransaction = 1,
    DisplayList = 2,
    Saved = 3
}

public enum TransactionTypes { 
    Unknown = 0,
    Credit = 1, //money coming in
    Debit = 2   // withdrawal from account
}
