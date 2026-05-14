using DeviceSimulator.Interfaces;
using DeviceSimulator.Models.Devices;

namespace DeviceSimulator.Models.Operations
{
    public abstract class SoftwareOperation : IOperation
    {
        private readonly string _softwareName;
        private readonly string? _requiredHardwareName;
        private readonly bool _desktopOnly;

        protected SoftwareOperation(
            string name,
            string softwareName,
            bool isIntensive,
            string? requiredHardwareName = null,
            bool desktopOnly = false)
        {
            Name = name;
            IsIntensive = isIntensive;
            _softwareName = softwareName;
            _requiredHardwareName = requiredHardwareName;
            _desktopOnly = desktopOnly;
        }

        public string Name { get; }
        public bool IsIntensive { get; }

        public virtual bool Execute(Device device, double hours)
        {
            if (device == null) return false;

            if (_desktopOnly && device is not DesktopComputer)
            {
                return false;
            }

            if (_requiredHardwareName != null)
            {
                if (device is not DesktopComputer desktop)
                {
                    return false;
                }

                if (!desktop.HasHardware(_requiredHardwareName))
                {
                    return false;
                }
            }

            return device.ExecuteSoftware(_softwareName, hours);
        }
    }
}