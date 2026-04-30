namespace DeviceSimulator.Interfaces
{
    public interface IHardware
    {
        string Name { get; }
        bool IsOptional { get; }
    }
}
