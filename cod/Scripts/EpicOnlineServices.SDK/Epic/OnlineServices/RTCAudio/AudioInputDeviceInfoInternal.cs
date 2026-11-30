using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioInputDeviceInfoInternal : IGettable<AudioInputDeviceInfo>
	{
		private int m_ApiVersion;

		private int m_DefaultDevice;

		private IntPtr m_DeviceId;

		private IntPtr m_DeviceName;

		public void Get(out AudioInputDeviceInfo other)
		{
			other = default(AudioInputDeviceInfo);
		}
	}
}
