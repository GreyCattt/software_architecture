using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Hardware
{
    public class Speakers : IPeripheral, IAudioDevice
    {
        public string Name => "Колонки";
    }

    public class Headset : IPeripheral, IAudioDevice
    {
        public string Name => "Гарнітура";
    }
}