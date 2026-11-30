using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct DestroySessionOptionsInternal : ISettable<DestroySessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public void Set(ref DestroySessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
