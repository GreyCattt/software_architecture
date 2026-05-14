namespace DeviceSimulator.Models.Operations
{
    public class VideoOperation : SoftwareOperation
    {
        public VideoOperation(string softwareName = "YouTube")
            : base("Перегляд відео", softwareName, isIntensive: true)
        {
        }
    }
}
