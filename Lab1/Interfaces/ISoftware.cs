namespace DeviceSimulator.Interfaces
{
    public interface ISoftware
    {
        string Name { get; }
        bool IsIntensive { get; }
        bool RequiresNetwork { get; }
        bool RequiresAudio { get; }
    }
}
