using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct OutputDeviceInformationInternal : IGettable<OutputDeviceInformation>
	{
		private int m_ApiVersion;

		private int m_DefaultDevice;

		private IntPtr m_DeviceId;

		private IntPtr m_DeviceName;

		public void Get(out OutputDeviceInformation other)
		{
			other = default(OutputDeviceInformation);
		}
	}
}
