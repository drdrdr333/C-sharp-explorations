using System;
using System.Collections.Generic;

namespace Lab4
{
    static class Utils
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static void Write<T>(T obj, ConsoleColor color) where T : notnull
        {
            var tempColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(obj.ToString());
            Console.ForegroundColor = tempColor;
        }

        public static void WriteLine<T>(T obj, ConsoleColor color) where T : notnull
        {
            var tempColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(obj.ToString());
            Console.ForegroundColor = tempColor;
        }

        public static bool EnumValueIsDefined<T>(object value) where T : struct, Enum
        {
            Type enumType = typeof(T);
            if (!enumType.IsDefined(typeof(FlagsAttribute), inherit: false))
            {
                return Enum.IsDefined(enumType, value);
            }
            if (value is not T && value is not IConvertible)
            {
                return false;
            }
            try
            {
                ulong bits = (ulong)Convert.ToInt64(value);
                ulong definedMask = 0;
                bool zeroDefined = false;

                foreach (T enumVal in Enum.GetValues(enumType))
                {
                    ulong enumBits = (ulong)Convert.ToInt64(enumVal);
                    definedMask |= enumBits;
                    if (enumBits == 0)
                    {
                        zeroDefined = true;
                    }
                }
                if (bits == 0)
                {
                    return zeroDefined;
                }
                return (bits & ~definedMask) == 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}