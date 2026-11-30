using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct SetInputDeviceSettingsOptionsInternal : ISettable<SetInputDeviceSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RealDeviceId;

		private int m_PlatformAEC;

		public void Set(ref SetInputDeviceSettingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
