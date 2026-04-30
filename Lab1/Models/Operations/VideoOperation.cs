using DeviceSimulator.Interfaces;
using DeviceSimulator.Models.Devices;

namespace DeviceSimulator.Models.Operations
{
    public class VideoOperation : IOperation
    {
        public string Name => "Перегляд відео";
        public bool IsIntensive => true; // Відео інтенсивне

        public bool Execute(Device device, double hours)
        {
            if (device == null) return false;
            
            // Встановлюємо YouTube як програму для перегляду відео
            var youtube = new Software.Software("YouTube", isIntensive: true, requiresNetwork: true, requiresAudio: true);
            
            if (device is DesktopComputer desktop)
            {
                desktop.InstallSoftware(youtube);
            }
            else if (device is Smartphone phone)
            {
                phone.InstallSoftware(youtube);
            }
            else
            {
                return false;
            }
            
            return device.ExecuteSoftware("YouTube", hours);
        }
    }
}
