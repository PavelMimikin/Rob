using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct SetOutputDeviceSettingsOptionsInternal : ISettable<SetOutputDeviceSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RealDeviceId;

		public void Set(ref SetOutputDeviceSettingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
