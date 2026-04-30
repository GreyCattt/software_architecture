using System;

namespace DeviceSimulator.Interfaces
{
    public interface IPowerSource
    {
        bool HasPower { get; }
        bool ConsumePower(bool isIntensive, double hours);
        event EventHandler? OnPowerDepleted;
    }
}