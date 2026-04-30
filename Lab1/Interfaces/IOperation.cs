using DeviceSimulator.Models.Devices;

namespace DeviceSimulator.Interfaces
{
    public interface IOperation
    {
        string Name { get; }
        bool IsIntensive { get; }
        bool Execute(Device device, double hours);
    }
}
