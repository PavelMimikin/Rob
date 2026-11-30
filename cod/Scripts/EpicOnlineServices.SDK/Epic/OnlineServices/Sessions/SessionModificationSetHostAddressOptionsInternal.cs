using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetHostAddressOptionsInternal : ISettable<SessionModificationSetHostAddressOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_HostAddress;

		public void Set(ref SessionModificationSetHostAddressOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
