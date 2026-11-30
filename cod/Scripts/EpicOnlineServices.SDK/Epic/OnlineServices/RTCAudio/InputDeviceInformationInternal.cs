using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct InputDeviceInformationInternal : IGettable<InputDeviceInformation>
	{
		private int m_ApiVersion;

		private int m_DefaultDevice;

		private IntPtr m_DeviceId;

		private IntPtr m_DeviceName;

		public void Get(out InputDeviceInformation other)
		{
			other = default(InputDeviceInformation);
		}
	}
}
