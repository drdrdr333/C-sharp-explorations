using System;

namespace Lab1
{
    public class SwitchCapability : ISwitchable
    {
        public bool IsOn { get; private set; }

        public void TurnOn() {
            IsOn = true;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Switch was turned on.");
            Console.ResetColor();
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Switch was turned off.");
            Console.ResetColor();
        }

        public SwitchCapability(bool isOn) => IsOn = isOn;
    }

    public class DimmingCapability : IDimmable 
    {
        public int Brightness { get; private set; }

        public void SetBrightness(int brightness) {
            if (brightness > 100 || brightness < 0) {
                throw new ArgumentOutOfRangeException($"Brightness setting: {brightness} must be between 0 and 100!");
            }
            Brightness = brightness;
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine($"Birghtness set to {Brightness}.");
            Console.ResetColor();
        }

        public DimmingCapability(int brightness) => SetBrightness(brightness);
    }

    public class TemperatureControlCapability : ITemperatureControllable 
    { 
        public double Temperature { get; private set; }

        public void SetTemperature(double temperature)
        {
            if (temperature > 90.00 || temperature < 60.00) {
                throw new ArgumentOutOfRangeException($"Temperature setting: {temperature} must be between 60 and 90!");
            }
            Temperature = temperature;
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine($"Temperature set to {Temperature}.");
            Console.ResetColor();
        }
        public TemperatureControlCapability(double temperature) => SetTemperature(temperature);
    }

    public class LockableCapability : ILockable
    {
        public bool IsLocked { get; private set; }
        private int Combination { get; set; } = 0;
        private void SetCombinationInternal(int combo) => SetCombination(Combination, combo);
        public void Lock() { 
            IsLocked = true;
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine($"Lock is engaged.");
            Console.ResetColor();
        }

        public void Unlock(int combo)
        {
            if (combo == Combination) { 
                IsLocked = false;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Lock is disengaged.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Incorrect code.");
            }
        }

        public bool ValidateRange(int comboValue) {
            if (comboValue < 0 || comboValue > 9999) {
                throw new ArgumentOutOfRangeException($"New combo: {comboValue} must be between 0 and 9999");
            }
            return true;
        }

        public void SetCombination(int oldCombo, int newCombo) {
            if (oldCombo == Combination && ValidateRange(newCombo))
            {
                Combination = newCombo;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Lock combinaion code updated.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Incorrect code.");
                Console.ResetColor();
            }
        }

        public LockableCapability(int combo, bool isLocked = false)
        {
            SetCombinationInternal(combo);
            IsLocked = isLocked;
        }
    }
}
