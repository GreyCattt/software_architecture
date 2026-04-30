using DeviceSimulator.Interfaces;
using DeviceSimulator.Models.Devices;

namespace DeviceSimulator.Models.Operations
{
	public class WorkOperation : IOperation
	{
		public string Name => "Робота";
		public bool IsIntensive => false; // Офісна робота неінтенсивна

		public bool Execute(Device device, double hours)
		{
			if (device == null) return false;

			// Встановлюємо MS Word як робоче програмне забезпечення
			var office = new Software.Software("MS Word", isIntensive: false, requiresNetwork: false, requiresAudio: false);

			if (device is DesktopComputer desktop)
			{
				desktop.InstallSoftware(office);
			}
			else if (device is Smartphone phone)
			{
				phone.InstallSoftware(office);
			}
			else
			{
				return false;
			}

			return device.ExecuteSoftware("MS Word", hours);
		}
	}
}
