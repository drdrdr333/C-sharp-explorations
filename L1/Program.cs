using System;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Work with Lock
            var smartLock = new SmartLock(new LockableCapability(5555, false));
            smartLock.Lockable.SetCombination(5555, 1234);
            smartLock.Lockable.Lock();

            smartLock.Lockable.Unlock(2222);
            smartLock.Lockable.Unlock(1234);

            // Including secondary call to pass through method - Extra-Credit - relock
            smartLock.Lock();

            // Including secondary call to pass through method - Extra-Credit
            smartLock.Unlock(4567);
            smartLock.Unlock(1234);

            // Work with light 
            var light = new SmartLight(new SwitchCapability(false), new DimmingCapability(75));
            light.Switchable.TurnOn();
            light.Dimmer.SetBrightness(100);
            light.Dimmer.SetBrightness(25);
            light.Switchable.TurnOff();

            // Work with thermostat 
            var thermostat = new SmartThermostat(new SwitchCapability(false), new
            TemperatureControlCapability(72));
            thermostat.Switchable.TurnOn();
            thermostat.TemperatureControl.SetTemperature(68);
            thermostat.Switchable.TurnOff();
        }
    }
}
