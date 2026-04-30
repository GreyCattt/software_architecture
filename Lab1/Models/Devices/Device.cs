using System;
using DeviceSimulator.Interfaces;
using DeviceSimulator.Models.Managers;

namespace DeviceSimulator.Models.Devices
{
    public class DeviceStateChangedEventArgs : EventArgs
    {
        public string Message { get; }
        public DeviceStateChangedEventArgs(string message) => Message = message;
    }

    public abstract class Device
    {
        public string DeviceName { get; }
        public bool IsOn { get; private set; } = true;

        // Managers
        protected PowerManager PowerManager { get; }
        protected SoftwareManager SoftwareManager { get; }
        protected HardwareManager HardwareManager { get; }
        protected NetworkManager NetworkManager { get; }
        protected AudioManager AudioManager { get; }

        public event EventHandler<DeviceStateChangedEventArgs>? OnStateChanged;
        public event EventHandler? OnTurnedOff;

        protected Device(string name, IPowerSource powerSource)
        {
            DeviceName = name;
            
            PowerManager = new PowerManager(powerSource);
            SoftwareManager = new SoftwareManager();
            HardwareManager = new HardwareManager();
            NetworkManager = new NetworkManager();
            AudioManager = new AudioManager();

            PowerManager.OnPowerDepleted += HandlePowerDepleted;
        }

        public bool ExecuteSoftware(string softwareName, double hours)
        {
            if (!IsOn)
            {
                NotifyState($"Помилка: {DeviceName} вимкнено.");
                return false;
            }

            var sw = SoftwareManager.GetSoftware(softwareName);
            if (sw == null)
            {
                NotifyState($"Помилка: ПЗ '{softwareName}' не встановлено.");
                return false;
            }

            if (sw.RequiresNetwork && !NetworkManager.IsConnected)
            {
                NotifyState($"Помилка: '{softwareName}' потребує підключення до мережі.");
                return false;
            }

            if (sw.RequiresAudio && !AudioManager.HasAudio)
            {
                NotifyState($"Помилка: '{softwareName}' потребує аудіопристрою (динаміки/гарнітура).");
                return false;
            }

            NotifyState($"Запуск '{softwareName}' на {hours} год...");

            bool powerSuccess = PowerManager.ConsumePower(sw.IsIntensive, hours);
            
            if (powerSuccess)
            {
                NotifyState($"Успішно виконано '{softwareName}'.");
                double batteryPercent = PowerManager.GetBatteryPercentage();
                if (batteryPercent >= 0)
                {
                    NotifyState($"Залишок заряду батареї: {batteryPercent:F1}%");
                }
                return true;
            }

            return false; 
        }

        public void TurnOff()
        {
            IsOn = false;
            NotifyState($"{DeviceName} вимкнено.");
            OnTurnedOff?.Invoke(this, EventArgs.Empty);
        }

        public bool HasPower()
        {
            return PowerManager.HasPower;
        }

        public bool IsNetworkConnected()
        {
            return NetworkManager.IsConnected;
        }

        public bool HasAudioDevice()
        {
            return AudioManager.HasAudio;
        }

        public double GetBatteryPercentage()
        {
            return PowerManager.GetBatteryPercentage();
        }

        private void HandlePowerDepleted(object? sender, EventArgs e)
        {
            TurnOff();
            NotifyState("Критичний рівень живлення! Пристрій вимикається.");
        }

        protected void NotifyState(string message)
        {
            OnStateChanged?.Invoke(this, new DeviceStateChangedEventArgs(message));
        }
    }
}