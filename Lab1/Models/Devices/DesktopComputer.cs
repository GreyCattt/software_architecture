using DeviceSimulator.Models.Hardware;
using DeviceSimulator.Models.Power;
using System.Collections.Generic;

namespace DeviceSimulator.Models.Devices
{
    public class DesktopComputer : Device
    {
        public DesktopComputer(MainsPower mains) : base("Комп'ютер", mains) 
        {
            // Встановлюємо обов'язкові компоненти для ПК
            var networkAdapter = new NetworkAdapter();
            HardwareManager.AttachHardware(networkAdapter);
            NetworkManager.SetNetworkAdapter(networkAdapter);
        }

        public void InstallSoftware(DeviceSimulator.Models.Software.Software software)
        {
            SoftwareManager.InstallSoftware(software);
        }

        public void UninstallSoftware(string softwareName)
        {
            SoftwareManager.UninstallSoftware(softwareName);
        }

        public void AttachHardware(DeviceSimulator.Interfaces.IHardware hardware)
        {
            HardwareManager.AttachHardware(hardware);
        }

        public void DetachHardware(string hardwareName)
        {
            HardwareManager.DetachHardware(hardwareName);
        }

        public void ConnectNetwork()
        {
            NetworkManager.Connect();
            NotifyState($"[{DeviceName}] Підключено до мережі");
        }

        public void DisconnectNetwork()
        {
            NetworkManager.Disconnect();
            NotifyState($"[{DeviceName}] Відключено від мережі");
        }

        public void ConnectAudio(DeviceSimulator.Interfaces.IAudioDevice audio)
        {
            AudioManager.ConnectAudio(audio);
            NotifyState($"[{DeviceName}] Підключено аудіопристрій: {audio.Name}");
        }

        public void DisconnectAudio()
        {
            AudioManager.DisconnectAudio();
            NotifyState($"[{DeviceName}] Відключено аудіопристрій");
        }

        public IEnumerable<string> GetAttachedHardware()
        {
            return HardwareManager.GetAttachedHardware();
        }

        public IEnumerable<string> GetInstalledSoftware()
        {
            return SoftwareManager.GetInstalledSoftware();
        }

        public bool HasHardware(string hardwareName)
        {
            return HardwareManager.HasHardware(hardwareName);
        }
    }
}