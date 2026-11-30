using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LocalRTCOptionsInternal : ISettable<LocalRTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_Flags;

		private int m_UseManualAudioInput;

		private int m_UseManualAudioOutput;

		private int m_LocalAudioDeviceInputStartsMuted;

		private IntPtr m_Reserved;

		public void Set(ref LocalRTCOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
