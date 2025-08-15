
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace Lab3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            Console.WriteLine("Multiple tests");
            Console.WriteLine(new string('=', 40));
            var t1 = Temperature.FromCelsius(100);
            var t2 = Temperature.FromFahrenheit(32);
            var t3 = Temperature.FromKelvin(273.15);

            Console.WriteLine($"t1 in Celsius: {t1:C}");
            Console.WriteLine($"t2 in Fahrenheit: {t2:F}");
            Console.WriteLine($"t3 in Kelvin: {t3:K}");
            Console.WriteLine($"t1 (all): {t1:C}, {t1:F}, {t1:K}");

            Console.WriteLine();
            Console.WriteLine("Operator tests");
            Console.WriteLine(new string('=', 40));

            var t4 = t1 - 10;
            var t5 = t2 + 10;

            Console.WriteLine($"t1 - 10 = {t4:C}");
            Console.WriteLine($"t2 + 10 = {t5:C}");
            Console.WriteLine($"t1 == t4? {t1 == t4}");
            Console.WriteLine($"t2 < t5? {t2 < t5.Celsius}");

            Console.WriteLine($"(double)t3 = {(double)t3}");
            Temperature freezing = 0; // Implicit from double 
            Console.WriteLine($"Freezing: {freezing:F}");

            var t = Temperature.FromCelsius(23);
            Console.WriteLine($"{t:F}");
            Console.WriteLine($"{t:K}");
            Console.WriteLine(t);

            Console.WriteLine();
            Console.WriteLine("EC Tests");
            Console.WriteLine(new string('=', 40));

            if (Temperature.TryParse("212 °F", null, out var boiling))
            {
                Console.WriteLine($"Parsed boil: {boiling}");
            }
        }
        

        public readonly record struct Temperature(double Celsius) : IFormattable, IParsable<Temperature> {
            public readonly double Fahreneiht => Celsius * 9 / 5 + 32;
            public readonly double Kelvin => Celsius + 273.15;
            public static Temperature FromCelsius(double c) { 
                Temperature temp = new Temperature(c);
                return temp;
            }

            public static Temperature FromFahrenheit(double f)
            {
                double cels = Math.Round((f - 32) * 5 / 9, 2);
                Temperature temp = new Temperature(cels);
                return temp;
            }

            public static Temperature FromKelvin(double k)
            {
                double cels = k - 273.15;
                Temperature temp = new Temperature(cels);
                return temp;
            }

            public static Temperature operator +(Temperature t, double value) {
                return new Temperature(t.Celsius + value);
            }

            public static Temperature operator -(Temperature t, double value)
            {
                return new Temperature(t.Celsius - value);
            }

            public static bool operator <(Temperature t, double value)
            {
                // Value type is unable to be null...
                if (t.Celsius < value) {
                    return true;
                }
                return false;
            }

            public static bool operator >(Temperature t, double value) => !(t < value);

            public static bool operator <=(Temperature t, double value) {
                if ((t.Celsius < value) || t.Celsius == value) {
                    return true;
                }
                return false;
            }

            public static bool operator >=(Temperature t, double value) => !(t <= value);

            public static explicit operator double(Temperature t) => t.Celsius;

            public static implicit operator Temperature(double celsius) => new Temperature(celsius);

            public override string ToString() => ToString();

            public string ToString(string theStuff) => ToString(theStuff, null);
            public string ToString(string? format, IFormatProvider? formatProvider)
            {
                string tempFormat = new TempFormatter().Format(format, this, formatProvider);
                return tempFormat;
            }

            public static bool TryParse([NotNullWhen(true)] string? input, IFormatProvider? provider, [MaybeNullWhen(false)] out Temperature result) {
                if (Double.TryParse(input.Substring(0, 3).TrimEnd(), out double res)) {
                    result = new Temperature(res);
                    return true;
                }
                result = default;
                return false;
            }

            public static Temperature Parse(string input, IFormatProvider? provider) {
                return new Temperature();
            }

        };

        public class TempFormatter : IFormatProvider, ICustomFormatter {
            public string Format(string? format, object? arg, IFormatProvider? formatProvider) {
                if(arg == null) throw new ArgumentNullException("arg");
                if (string.IsNullOrEmpty(format)) format = "C";
                string res = "";
                if (arg is Temperature temp) {
                    switch (format.ToLower().First())
                    {
                        case 'k':
                            res = $"{temp.Kelvin:000.00} K";
                            break;
                        case 'f':
                            res = $"{temp.Fahreneiht:0.00} {Convert.ToChar(176)}F";
                            break;
                        default:
                            res = $"{temp.Celsius:0.00} {Convert.ToChar(176)}C";
                            break;

                    }
                    return res;
                }
                return res;
            }

            public object? GetFormat(Type? formatType) {
                if (typeof(ICustomFormatter).Equals(formatType)) return this;
                return null;
            }
        }

    }

}
