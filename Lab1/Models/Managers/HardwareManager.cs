using System;
using System.Collections.Generic;
using System.Linq;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Managers
{
    public class HardwareManager
    {
        private readonly Dictionary<string, IHardware> _hardware = new();

        public event EventHandler<HardwareEventArgs>? OnHardwareAttached;
        public event EventHandler<HardwareEventArgs>? OnHardwareDetached;

        public bool AttachHardware(IHardware hardware)
        {
            if (hardware == null) return false;

            if (_hardware.ContainsKey(hardware.Name))
                return false;

            _hardware[hardware.Name] = hardware;
            OnHardwareAttached?.Invoke(this, new HardwareEventArgs(hardware.Name, "підключено"));
            return true;
        }

        public bool DetachHardware(string hardwareName)
        {
            if (_hardware.Remove(hardwareName))
            {
                OnHardwareDetached?.Invoke(this, new HardwareEventArgs(hardwareName, "відключено"));
                return true;
            }
            return false;
        }

        public IHardware? GetHardware(string name)
        {
            return _hardware.TryGetValue(name, out var hw) ? hw : null;
        }

        public bool HasHardware(string name)
        {
            return _hardware.ContainsKey(name);
        }

        public IEnumerable<string> GetAttachedHardware()
        {
            return _hardware.Keys;
        }
    }

    public class HardwareEventArgs : EventArgs
    {
        public string HardwareName { get; }
        public string Action { get; }

        public HardwareEventArgs(string hardwareName, string action)
        {
            HardwareName = hardwareName;
            Action = action;
        }
    }
}

