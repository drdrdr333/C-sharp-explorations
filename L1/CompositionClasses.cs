using System;

namespace Lab1
{
    public class SmartLight
    {
        public ISwitchable Switchable { get; }
        public IDimmable Dimmer { get; }

        public SmartLight(ISwitchable switchable, IDimmable dimmer)
        {
            Switchable = switchable;
            Dimmer = dimmer;
        }

    }

    public class SmartThermostat
    {
        public ISwitchable Switchable { get; }
        public ITemperatureControllable TemperatureControl { get; }

        public SmartThermostat(ISwitchable switchable, ITemperatureControllable temperatureControl)
        {
            Switchable = switchable;
            TemperatureControl = temperatureControl;
        }
    }

    public class SmartLock
    {
        public ILockable Lockable { get; }

        public SmartLock(ILockable lockable)
        {
            Lockable = lockable;
        }

        //Pass through method examples - Extra-Credit
        public void Lock() => Lockable.Lock();

        public void Unlock(int combo) => Lockable.Unlock(combo);

    }
}
