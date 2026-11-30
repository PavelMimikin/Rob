using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct SetAudioInputSettingsOptionsInternal : ISettable<SetAudioInputSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_DeviceId;

		private float m_Volume;

		private int m_PlatformAEC;

		public void Set(ref SetAudioInputSettingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
