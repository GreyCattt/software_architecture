using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Software
{
    public class Software : ISoftware
    {
        public string Name { get; }
        public bool IsIntensive { get; }
        public bool RequiresNetwork { get; }
        public bool RequiresAudio { get; }

        public Software(string name, bool isIntensive, bool requiresNetwork, bool requiresAudio)
        {
            Name = name;
            IsIntensive = isIntensive;
            RequiresNetwork = requiresNetwork;
            RequiresAudio = requiresAudio;
        }
    }
}