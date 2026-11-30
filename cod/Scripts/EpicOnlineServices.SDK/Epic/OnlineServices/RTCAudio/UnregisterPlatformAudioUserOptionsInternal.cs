using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UnregisterPlatformAudioUserOptionsInternal : ISettable<UnregisterPlatformAudioUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public void Set(ref UnregisterPlatformAudioUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
