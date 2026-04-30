using System;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Power
{
    public class MainsPower : IPowerSource
    {
        public bool HasPower { get; private set; }
        public event EventHandler? OnPowerDepleted;

        public MainsPower(bool isActive)
        {
            HasPower = isActive;
        }

        public void SetPowerState(bool isActive)
        {
            HasPower = isActive;
            if (!isActive)
            {
                OnPowerDepleted?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool ConsumePower(bool isIntensive, double hours)
        {
            return HasPower; 
        }
    }
}