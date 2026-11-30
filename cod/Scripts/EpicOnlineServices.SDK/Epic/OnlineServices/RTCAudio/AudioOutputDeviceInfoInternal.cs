using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioOutputDeviceInfoInternal : IGettable<AudioOutputDeviceInfo>
	{
		private int m_ApiVersion;

		private int m_DefaultDevice;

		private IntPtr m_DeviceId;

		private IntPtr m_DeviceName;

		public void Get(out AudioOutputDeviceInfo other)
		{
			other = default(AudioOutputDeviceInfo);
		}
	}
}
