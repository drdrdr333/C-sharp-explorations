namespace CoreUtilities;

using System.Globalization;
using System.Numerics;


public static class ConsoleHelpers
{
    #region Properties
    private static ConsoleColor PromptColor { get; set; }
    private static ConsoleColor InputColor { get; set; }
    private static ConsoleColor ErrorColor { get; set; }
    #endregion Properties

    #region Constructors
    /// <summary>
    /// Initialize the static fields
    /// </summary>
    static ConsoleHelpers()
    {
        // These could also have been set in the initializers for the fields...
        PromptColor = ConsoleColor.White;
        InputColor = ConsoleColor.Yellow;
        ErrorColor = ConsoleColor.Red;
    }
    #endregion Constructors

    #region Public Methods
    /// <summary>
    /// Prints a border using the given character and length
    /// </summary>
    /// <param name="ch">Character to print</param>
    /// <param name="length">Number of characters to print.  If 0 then the length is the window's width.</param>
    public static void WriteBorder(char ch = '=', int length = 0)
    {
        // Remember original console color so we can set it back when exiting
        ConsoleColor originalColor = Console.ForegroundColor;
        try
        {
            int row = Console.CursorTop;
            Console.SetCursorPosition(0, row);
            if (length <= 0)
            {
                length = Console.WindowWidth;
            }
            Utils.WriteLine(new string(ch, length), PromptColor);
            Console.SetCursorPosition(0, row + 1);
        }
        catch (
        Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }

    /// <summary>
    /// Gets a bool from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <returns>Bool value entered by user</returns>
    /// <remarks>Accepts 'y', 'yes', 'true', '1' as true, the rest false</remarks>
    public static bool ReadBool(string prompt)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        try
        {
            string input = PromptUser(prompt);
            input = input.ToLower().Trim();
            if ((input == "y") || (input == "yes") || (input == "true") || (input == "1"))
            {
                return true;
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return false;
    }

    /// <summary>
    /// Gets a string from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <param name="minLength">Minimum length of the string</param>
    /// <param name="maxLength">Maximum length of string to get (0 = unlimited)</param>
    /// <returns>String value entered by user</returns>
    public static string ReadString(string prompt, int minLength = 0, int maxLength = 0)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        string input = string.Empty;
        try
        {
            bool done = false;
            while (!done)
            {
                done = true;
                input = PromptUser(prompt);
                if ((maxLength > 0) && (input.Length > maxLength))
                {
                    input = input[..maxLength];
                }
                if (input.Length < minLength)
                {
                    // Out of range
                    Utils.WriteLine($"The text entered must be at least {minLength} characters in length. Please try again.", ErrorColor);
                    done = false;
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return input;
    }

    /// <summary>
    /// Gets a char from the user and does not require the enter key to be pressed.
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <param name="validChars">List of chars to be accepted.  If null or empty, any character.</param>
    /// <returns>char value entered by user</returns>
    public static char ReadChar(string prompt, char[]? validChars = null)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        char input = char.MinValue;
        try
        {
            // Prompt and get user input
            Utils.Write(prompt, PromptColor);
            bool done = false;
            while (!done)
            {
                var info = Console.ReadKey(true);
                input = info.KeyChar;

                if (validChars == null || validChars.Length == 0 || validChars.Contains(input))
                {
                    Utils.WriteLine(input.ToString(), InputColor);
                    done = true;
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return input;
    }

    /// <summary>
    /// Gets a date from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <param name="minValue">Input value must be greater than or equal to this</param>
    /// <param name="maxValue">Input value must be less than or equal to this</param>
    /// <returns>DateTime value entered by the user within the expected range</returns>
    /// <remarks>This function will not exit until the user gives a valid input</remarks>
    public static DateTime ReadDate(string prompt, DateTime minValue, DateTime maxValue)
    {
        // Remember original console color so we can set it back when exiting
        ConsoleColor originalColor = Console.ForegroundColor;
        DateTime value = DateTime.MinValue;
        if (minValue > maxValue)
        {
            Utils.Swap(ref minValue, ref maxValue);
        }
        try
        {
            bool done = false;
            while (!done)
            {
                string input = PromptUser(prompt);
                // Check for valid type
                if (DateTime.TryParse(input, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.AssumeLocal, out value))
                {
                    // Good type, now check range
                    if ((value >= minValue) && (value <= maxValue))
                    {
                        // This will allow the loop to exit.
                        done = true;
                    }
                    else
                    {
                        // Out of range
                        Utils.WriteLine($"The value entered was not between {minValue:d} and {maxValue:d}. Please try again.", ErrorColor);
                    }
                }
                else
                {
                    // Not the correct type
                    Utils.WriteLine("The value entered was not a date. Please try again.", ErrorColor);
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return value;
    }

    //========================================================================================
    // ReadInt() is provided as reference only as a guide for implementing ReadNumber().
    //========================================================================================

    /// <summary>
    /// Gets an int from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <param name="minValue">Input value must be greater than or equal to this</param>
    /// <param name="maxValue">Input value must be less than or equal to this</param>
    /// <returns>Integer value entered by the user within the expected range</returns>
    /// <remarks>This function will not exit until the user gives a valid input</remarks>
    [Obsolete]
    public static int ReadInt(string prompt, int minValue = int.MinValue, int maxValue = int.MaxValue)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        int value = default;
        try
        {
            bool done = false;
            while (!done)
            {
                string input = PromptUser(prompt);
                // Check for valid type
                if (int.TryParse(input, NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands, NumberFormatInfo.CurrentInfo, out value))
                {
                    // Good type, now check range
                    if ((value >= minValue) && (value <= maxValue))
                    {
                        // This will allow the loop to exit.
                        done = true;
                    }
                    else
                    {
                        // Out of range
                        Utils.WriteLine($"The value must be between {minValue} and {maxValue}. Please try again.", ErrorColor);
                    }
                }
                else
                {
                    // Not the correct type
                    Utils.WriteLine("The value entered was not an integer. Please try again.", ErrorColor);
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return value;
    }

    /// <summary>
    /// Gets a number from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <param name="minValue">Input value must be greater than or equal to this</param>
    /// <param name="maxValue">Input value must be less than or equal to this</param>
    /// <returns>Byte value entered by the user within the expected range</returns>
    /// <remarks>This function will not exit until the user gives a valid input</remarks>
    public static T ReadNumber<T>(string prompt, T minValue, T maxValue) where T : INumber<T>
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        if (minValue > maxValue)
        {
            Utils.Swap(ref minValue, ref maxValue);
        }
        try
        {
            bool done = false;
            while (!done)
            {
                string input = PromptUser(prompt);
                // Check for valid type
                if (T.TryParse(input, null, out T? value))
                {
                    // Good type, now check range
                    if ((value >= minValue) && (value <= maxValue))
                    {
                        // This will allow the loop to exit.
                        return value;
                    }
                    else
                    {
                        // Out of range
                        Utils.WriteLine($"The value must be between {minValue} and {maxValue}. Please try again.", ErrorColor);
                    }
                }
                else
                {
                    // Not the correct type
                    Utils.WriteLine("The value entered was not valid. Please try again.", ErrorColor);
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return T.Zero;
    }

    /// <summary>
    /// Gets an enum value from the user
    /// </summary>
    /// <param name="prompt">Prompt to display to the user</param>
    /// <typeparam name="T">Enum type</typeparam>
    /// <returns>Enum value entered by the user within the enum's range</returns>
    /// <remarks>This function will not exit until the user gives a valid input.  Also, the input can be either the number or text of the enum.</remarks>
    public static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        var originalColor = Console.ForegroundColor;
        try
        {
            var type = typeof(T);
            bool isFlagsEnum = Attribute.IsDefined(type, typeof(FlagsAttribute));

            while (true)
            {
                Utils.WriteLine(prompt, PromptColor);
                if (isFlagsEnum)
                    Utils.WriteLine("(Separate multiple names with commas)", PromptColor);

                var values = Enum.GetValues<T>();

                foreach (var val in values)
                {
                    if (isFlagsEnum)
                    {
                        Utils.WriteLine($"  {val:G}", InputColor);
                    }
                    else
                    {
                        Utils.Write("  [", PromptColor);
                        Utils.Write($"{val:D}", InputColor);
                        Utils.Write("] - ", PromptColor);
                        Utils.WriteLine($"{val:G}", InputColor);
                    }
                }

                Utils.Write("Value: ", PromptColor);
                Console.ForegroundColor = InputColor;
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input) && Enum.TryParse<T>(input, true, out T parsed))
                {
                    if ((isFlagsEnum && Utils.EnumValueIsDefined<T>(parsed)) || (!isFlagsEnum && Enum.IsDefined(type, parsed)))
                    {
                        return parsed;
                    }
                }
                Utils.WriteLine("The value entered does not exist in the value list. Please try again.", PromptColor);
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return default(T);
    }

    /// <summary>
	/// Displays a list of values and asks the use to enter an index corresponding to one of the values.
	/// </summary>
	/// <param name="items">List of items to choose from</param>
	/// <returns>Item selected</returns>
	public static int PickFromList<T>(List<T> items)
    {
        // Remember original console color so we can set it back when exiting
        ConsoleColor originalColor = Console.ForegroundColor;
        int index = 0;

        try
        {
            // Prompt and get user input
            Utils.WriteLine("Select index from list:", PromptColor);

            // Enumerate the values for the user
            int padding = (int)Math.Floor(Math.Log10(items.Count - 1)) + 1;
            for (int i = 0; i < items.Count; i++)
            {
                Utils.Write(i.ToString().PadLeft(padding), PromptColor);
                Utils.WriteLine($". {items[i]}", InputColor);
            }
            while (true)
            {
                index = ReadNumber<int>("Value: ", 0, items.Count - 1);
                if (index < 0 || index > items.Count)
                {
                    Utils.WriteLine("The value entered was out of range. Please try again.", ErrorColor);
                }
                else
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Utils.WriteLine($"An unexpected error occurred: {ex.Message}", ErrorColor);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
        return index;
    }
    #endregion Public Methods

    #region Private Methods
    /// <summary>
    /// Prompt user and read string
    /// </summary>
    /// <param name="prompt">Prompt to display tto the user</param>
    /// <returns></returns>
    private static string PromptUser(string prompt)
    {
        // Prompt and get user input
        Utils.Write(prompt, PromptColor);
        Console.ForegroundColor = InputColor;
        string input = Console.ReadLine() ?? string.Empty;
        return input;
    }
    #endregion Private Methods
}