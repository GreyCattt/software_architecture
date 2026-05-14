namespace DeviceSimulator.Models.Operations
{
	public class WorkOperation : SoftwareOperation
	{
		public WorkOperation(string softwareName = "MS Word")
			: base("Робота", softwareName, isIntensive: false)
		{
		}
	}
}
