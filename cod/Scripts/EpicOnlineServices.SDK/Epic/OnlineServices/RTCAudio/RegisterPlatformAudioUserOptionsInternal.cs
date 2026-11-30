using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct RegisterPlatformAudioUserOptionsInternal : ISettable<RegisterPlatformAudioUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public void Set(ref RegisterPlatformAudioUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
