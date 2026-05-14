using DeviceSimulator.Models.Devices;
using DeviceSimulator.Models.Hardware;
using DeviceSimulator.Models.Power;

namespace DeviceSimulator.Models.Factories
{
    public static class DeviceFactory
    {
        public static DesktopComputer CreateDesktopComputer(
            MainsPower mains,
            bool addGraphicsCard = false,
            string? memoryLabel = null,
            bool connectNetwork = false,
            bool connectAudio = false)
        {
            var desktopComputer = new DesktopComputer(mains);

            if (addGraphicsCard)
            {
                desktopComputer.AttachHardware(new VideoCard("RTX 4090"));
            }

            if (!string.IsNullOrWhiteSpace(memoryLabel))
            {
                desktopComputer.AttachHardware(new Memory(memoryLabel));
            }

            if (connectNetwork)
            {
                desktopComputer.ConnectNetwork();
            }

            if (connectAudio)
            {
                desktopComputer.ConnectAudio(new Headset());
            }

            return desktopComputer;
        }

        public static Smartphone CreateSmartphone(
            Battery battery,
            bool connectNetwork = false,
            bool connectHeadphones = false)
        {
            var smartphone = new Smartphone(battery);

            if (connectNetwork)
            {
                smartphone.ConnectNetwork();
            }

            if (connectHeadphones)
            {
                smartphone.ConnectHeadphones(new Headset());
            }

            return smartphone;
        }
    }
}