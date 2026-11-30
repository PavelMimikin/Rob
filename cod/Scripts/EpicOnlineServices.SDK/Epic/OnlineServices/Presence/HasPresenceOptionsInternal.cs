using System;

namespace Epic.OnlineServices.Presence
{
	internal struct HasPresenceOptionsInternal : ISettable<HasPresenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref HasPresenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
