using System;

namespace Lab1
{
    ///<summary>
    /// Defines behavior of a switchable device
    ///</summary>  
    public interface ISwitchable
    {
        ///<summary>
        /// Turns device on
        ///</summary>
        void TurnOn();

        ///<summary>
        /// Turns device off
        ///</summary>
        void TurnOff();

        ///<summary>
        /// Determines if device is on
        ///</summary>
        
        bool IsOn { get; }
    }

    public interface IDimmable
    {
            ///<summary>
            /// Sets the brightness level of a device (suggested 1-100) 
            ///</summary>
            void SetBrightness(int brightness);

            ///<summary>
            /// Gets the current brightness level 
            ///</summary>
            int Brightness { get; }
        }

    public interface ITemperatureControllable
    {
            ///<summary>
            /// Sets temperature of a device with a thermostat
            ///</summary>
            void SetTemperature(double temperature);

            ///<summary>
            /// Gets current temperature
            ///</summary>
            double Temperature { get; }
        }

    public interface ILockable
    {
            ///<summary>
            /// Locks a device
            ///</summary>
            void Lock();

            ///<summary>
            /// Unlocks a device with the given combination
            ///</summary>
            void Unlock(int combo);

            ///<summary>
            /// Sets the device's combination
            ///</summary>
            void SetCombination(int oldCombo, int newCombo);

            ///<summary>
            /// Determines if the device is locked
            ///</summary>
            bool IsLocked { get; }
        }
    }
