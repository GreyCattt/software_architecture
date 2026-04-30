using DeviceSimulator.Models.Hardware;
using DeviceSimulator.Models.Power;

namespace DeviceSimulator.Models.Devices
{
    public class Smartphone : Device
    {
        public Smartphone(Battery battery) : base("Смартфон", battery)
        {
            // Встановлюємо обов'язкові компоненти для смартфона
            var networkAdapter = new NetworkAdapter();
            HardwareManager.AttachHardware(networkAdapter);
            NetworkManager.SetNetworkAdapter(networkAdapter);
            
            // Смартфон має вбудовані динаміки
            AudioManager.ConnectAudio(new Speakers());
        }

        public void InstallSoftware(DeviceSimulator.Models.Software.Software software)
        {
            SoftwareManager.InstallSoftware(software);
        }

        public void UninstallSoftware(string softwareName)
        {
            SoftwareManager.UninstallSoftware(softwareName);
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

        public void ConnectHeadphones(DeviceSimulator.Interfaces.IAudioDevice audio)
        {
            AudioManager.ConnectAudio(audio);
            NotifyState($"[{DeviceName}] Підключено: {audio.Name}");
        }

        public void DisconnectHeadphones()
        {
            AudioManager.DisconnectAudio();
            AudioManager.ConnectAudio(new Speakers()); // Повертаємо до вбудованих динаміків
            NotifyState($"[{DeviceName}] Повернено до вбудованих динаміків");
        }
    }
}