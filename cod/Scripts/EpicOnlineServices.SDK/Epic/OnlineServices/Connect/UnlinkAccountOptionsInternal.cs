using System;

namespace Epic.OnlineServices.Connect
{
	internal struct UnlinkAccountOptionsInternal : ISettable<UnlinkAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref UnlinkAccountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
