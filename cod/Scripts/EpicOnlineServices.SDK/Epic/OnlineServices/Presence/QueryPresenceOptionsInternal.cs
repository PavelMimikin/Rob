using System;

namespace Epic.OnlineServices.Presence
{
	internal struct QueryPresenceOptionsInternal : ISettable<QueryPresenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref QueryPresenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
