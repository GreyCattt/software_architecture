namespace DeviceSimulator.Models.Operations
{
    public class GameOperation : SoftwareOperation
    {
        public GameOperation(string gameName, string requiredHardwareName)
            : base("Гра", gameName, isIntensive: true, requiredHardwareName, desktopOnly: true)
        {
        }
    }
}

