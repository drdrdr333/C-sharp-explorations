using System;

namespace Lab3
{
    public class TestLab3
    {
        public static string TestString(string NumberOfTest, string result, bool expectedBool){
            string res = $"{NumberOfTest}: Result = {result} Expected: {expectedBool}";
            return res;
        }

        public static bool TestTemperatureCreate(Program.Temperature newTemp)
        {
            Program.Temperature testTemp = new Program.Temperature();
            if (newTemp.Equals(testTemp)) {
                return true;
            }
            return false;
        }

        public static bool TestCelsius(Program.Temperature newTemp) {
            double celCheck = (newTemp.Fahreneiht - 32) * 5 / 9;
            if (Math.Round(celCheck, 2) == newTemp.Celsius) { 
                return true;
            };
            return false;
        }
    }

}
