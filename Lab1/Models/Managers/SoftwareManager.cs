using System;
using System.Collections.Generic;
using System.Linq;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Managers
{
    public class SoftwareManager
    {
        private readonly Dictionary<string, ISoftware> _installedSoftware = new();

        public event EventHandler<SoftwareEventArgs>? OnSoftwareInstalled;
        public event EventHandler<SoftwareEventArgs>? OnSoftwareUninstalled;

        public bool InstallSoftware(ISoftware software)
        {
            if (software == null) return false;
            
            if (_installedSoftware.ContainsKey(software.Name))
                return false;

            _installedSoftware[software.Name] = software;
            OnSoftwareInstalled?.Invoke(this, new SoftwareEventArgs(software.Name, "встановлено"));
            return true;
        }

        public bool UninstallSoftware(string softwareName)
        {
            if (_installedSoftware.Remove(softwareName))
            {
                OnSoftwareUninstalled?.Invoke(this, new SoftwareEventArgs(softwareName, "видалено"));
                return true;
            }
            return false;
        }

        public ISoftware? GetSoftware(string name)
        {
            return _installedSoftware.TryGetValue(name, out var sw) ? sw : null;
        }

        public bool IsSoftwareInstalled(string name)
        {
            return _installedSoftware.ContainsKey(name);
        }

        public IEnumerable<string> GetInstalledSoftware()
        {
            return _installedSoftware.Keys;
        }
    }

    public class SoftwareEventArgs : EventArgs
    {
        public string SoftwareName { get; }
        public string Action { get; }

        public SoftwareEventArgs(string softwareName, string action)
        {
            SoftwareName = softwareName;
            Action = action;
        }
    }
}
