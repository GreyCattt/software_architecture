using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Hardware
{
    public class VideoCard : IHardware
    {
        public string Name { get; }
        public bool IsOptional => false;

        public VideoCard(string name)
        {
            Name = name;
        }
    }

    public class Memory : IHardware
    {
        public string Name { get; }
        public bool IsOptional => false;

        public Memory(string name)
        {
            Name = name;
        }
    }

    public class NetworkAdapter : IHardware
    {
        public string Name { get; }
        public bool IsOptional => true;

        public NetworkAdapter(string name = "Мережевий адаптер")
        {
            Name = name;
        }
    }
}