using Lab4;
using System.Numerics;
using System.Windows.Markup;
using static Lab4.Program;

namespace Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            TestUtils();

            void TestUtils()
            {
                // Test EnumValueIsDefined()
                //Console.WriteLine("Testing [Flags] enum (Permissions):");
                //TestEnum<Permissions>(0);
                //TestEnum<Permissions>(1);
                //TestEnum<Permissions>(3);
                //TestEnum<Permissions>(15);

                //TestEnum<Permissions>(1 | 2 | 8);   // True (Read, Write, Admin) 
                //TestEnum<Permissions>(16);      // False (bit not defined) 
                //TestEnum<Permissions>(7);       // True (Read | Write | Execute) 

                //Console.WriteLine("Testing regular enum (Status):");
                //TestEnum<Status>(0);   // True (Pending) 
                //TestEnum<Status>(1);   // True (Approved) 
                //TestEnum<Status>(3);   // False (3 not defined) 
                //TestEnum<Status>(-1);  // False 
                //TestEnum<Status>(2);   // True (Rejected)

                // Test ReadNumber()
                //int getInt = ConsoleHelpers.ReadNumber<int>("Please enter a number between 1 and 100: ", 1, 100);
                //Console.WriteLine($"You entered: {getInt}");
                //BigInteger getBigInt = ConsoleHelpers.ReadNumber<BigInteger>(
                //"Please enter a big number between 0 and 99999999999999999999999999999: ",
                //BigInteger.Zero,
                //BigInteger.Parse("99999999999999999999999999999"));
                //Console.WriteLine($"You entered: {getBigInt:N0}");

                //List<string> l1 = ["Cat", "Dog", "Bird", "Hamster"];
                //int petIndex = ConsoleHelpers.PickFromList(l1);
                //Console.WriteLine($"You selected: {petIndex}, {l1[petIndex]}");

                Status s1 = ConsoleHelpers.ReadEnum<Status>("Enter a status: ");
                Console.WriteLine($"You entered: {s1:D}, {s1:G}");

            }

            void TestEnum<T>(object value) where T : struct, Enum
            {
                bool result = Utils.EnumValueIsDefined<T>(value);
                Console.WriteLine($"EnumValueIsDefined<{typeof(T).Name}>({value}) => {result}");
            }
        }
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
        }


    }
