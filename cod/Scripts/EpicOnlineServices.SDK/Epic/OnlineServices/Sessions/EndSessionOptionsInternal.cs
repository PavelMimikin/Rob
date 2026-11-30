using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct EndSessionOptionsInternal : ISettable<EndSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public void Set(ref EndSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
