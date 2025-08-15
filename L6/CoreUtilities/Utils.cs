namespace CoreUtilities;

public static class Utils
{
    /// <summary>
    /// Swaps two values
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="a"></param>
    /// <param name="b"></param>
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    /// <summary>
    /// Determines if the given value is defined 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool EnumValueIsDefined<T>(object value) where T : struct, Enum
    {
        Type enumType = typeof(T);

        // Check if enum is marked with [Flags]
        if (!enumType.IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return Enum.IsDefined(enumType, value);
        }

        if (value is not T && value is not IConvertible)
            return false;

        ulong bits;
        try
        {
            bits = Convert.ToUInt64(value);
        }
        catch
        {
            return false;
        }

        ulong definedMask = 0;
        bool zeroDefined = false;

        foreach (T enumValue in Enum.GetValues(enumType))
        {
            ulong enumBits = Convert.ToUInt64(enumValue);
            definedMask |= enumBits;

            if (enumBits == 0)
                zeroDefined = true;
        }

        if (bits == 0)
            return zeroDefined;

        return (bits & ~definedMask) == 0;
    }


    /// <summary>
    /// Writes the text using the given color
    /// </summary>
    /// <param name="obj">Object to write</param>
    /// <param name="color">Color of the text</param>
    public static void Write<T>(T obj, ConsoleColor color) where T : notnull
    {
        ConsoleColor currentColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(obj.ToString());
        Console.ForegroundColor = currentColor;
    }

    /// <summary>
    /// Writes the text using the given color and adds a linefeed
    /// </summary>
    /// <param name="obj">Object to write</param>
    /// <param name="color">Color of the text</param>
    public static void WriteLine<T>(T obj, ConsoleColor color) where T : notnull
    {
        ConsoleColor currentColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(obj.ToString());
        Console.ForegroundColor = currentColor;
    }
}
