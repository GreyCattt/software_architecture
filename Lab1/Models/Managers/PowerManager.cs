using System;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Managers
{
    public class PowerManager
    {
        private IPowerSource? _powerSource;

        public bool HasPower => _powerSource?.HasPower ?? false;
        
        public event EventHandler? OnPowerDepleted;

        public PowerManager(IPowerSource powerSource)
        {
            _powerSource = powerSource;
            if (_powerSource != null)
            {
                _powerSource.OnPowerDepleted += (s, e) => OnPowerDepleted?.Invoke(this, e);
            }
        }

        public void SetPowerSource(IPowerSource powerSource)
        {
            _powerSource = powerSource;
        }

        public bool ConsumePower(bool isIntensive, double hours)
        {
            return _powerSource?.ConsumePower(isIntensive, hours) ?? false;
        }

        public double GetBatteryPercentage()
        {
            if (_powerSource is DeviceSimulator.Models.Power.Battery battery)
            {
                return battery.CurrentChargePercentage;
            }
            return -1; // Not applicable for MainsPower
        }
    }
}

