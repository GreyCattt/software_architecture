using System;
using DeviceSimulator.Enums;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Power
{
    public class Battery : IPowerSource
    {
        public bool HasPower => CurrentChargePercentage > 0;
        public double CurrentChargePercentage { get; private set; } = 100.0;
        private readonly BatteryType _type;

        public event EventHandler? OnPowerDepleted;

        public Battery(BatteryType type)
        {
            _type = type;
        }

        public bool ConsumePower(bool isIntensive, double hours)
        {
            if (!HasPower) return false;

            double maxHours = GetMaxHours(_type, isIntensive);
            double percentageConsumedPerHour = 100.0 / maxHours;
            double totalConsumed = percentageConsumedPerHour * hours;

            CurrentChargePercentage -= totalConsumed;

            if (CurrentChargePercentage <= 0)
            {
                CurrentChargePercentage = 0;
                OnPowerDepleted?.Invoke(this, EventArgs.Empty);
                return false;
            }
            return true;
        }

        private double GetMaxHours(BatteryType type, bool isIntensive)
        {
            return type switch
            {
                BatteryType.Phone => isIntensive ? 16.0 : 48.0,
                BatteryType.HighCapacity => isIntensive ? 4.0 : 12.0,
                _ => throw new ArgumentException("Невідомий тип батареї")
            };
        }
    }
}