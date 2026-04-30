using DeviceSimulator.Interfaces;
using DeviceSimulator.Models.Devices;
using DeviceSimulator.Models.Hardware;

namespace DeviceSimulator.Models.Operations
{
    public class GameOperation : IOperation
    {
        public string Name => "Гра";
        public bool IsIntensive => true; // Ігри інтенсивні

        public bool Execute(Device device, double hours)
        {
            if (device == null) return false;

            var desktop = device as DesktopComputer;
            if (desktop == null) return false;

            // Перевірка наявності відеокарти для ігор
            if (!desktop.HasHardware("RTX 4090"))
            {
                return false;
            }
            
            // Встановлюємо гру як програму
            var game = new Software.Software("Cyberpunk", isIntensive: true, requiresNetwork: false, requiresAudio: true);
            desktop.InstallSoftware(game);
            
            return desktop.ExecuteSoftware("Cyberpunk", hours);
        }
    }
}

