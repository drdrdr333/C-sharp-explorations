using CoreUtilities;
using FileUtils;


//Part II
Status s1 = ConsoleHelpers.ReadEnum<Status>("Enter a status:");


Console.WriteLine($"You entered: {s1:D}, {s1:G}");

Permissions p1 = ConsoleHelpers.ReadEnum<Permissions>("Enter permission(s): ");
Console.WriteLine($"You entered: {p1:D}, {p1:G}");

List<string> l1 = ["Cat", "Dog", "Bird", "Hamster"];
int petIndex = ConsoleHelpers.PickFromList(l1);
Console.WriteLine($"You selected: {petIndex}, {l1[petIndex]}");


BinarySearchTree<string> bst = new();
bst.Add("F");
bst.Add("A");
bst.Add("D");
bst.Add("L");
bst.Add("G");
bst.Add("Z");
bst.Add("Y");
bst.Add("C");
bst.Add("F");  // Ignored 
bst.Add("H");
bst.Add("B");
bst.Add("O");

var list = bst.ToList();
Console.WriteLine("Tree to list:");
Console.WriteLine(string.Join(", ", list));

var picked = ConsoleHelpers.PickFromList(list);
Console.WriteLine($"You picked [{picked}]: {list[picked]}");

int x = 5;
int y = 9;
Console.WriteLine($"Before swap: x: {x}, y: {y}");
Utils.Swap(ref x, ref y);
Console.WriteLine($"After swap: x:{x}, y: {y}");

//Part III
FileUtilities.WriteTextToFile("test.txt", "test\tHello\nWorld!!!");


[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
    Admin = 8
}

public enum Status
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}