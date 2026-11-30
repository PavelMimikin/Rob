using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct SetAudioOutputSettingsOptionsInternal : ISettable<SetAudioOutputSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_DeviceId;

		private float m_Volume;

		public void Set(ref SetAudioOutputSettingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
