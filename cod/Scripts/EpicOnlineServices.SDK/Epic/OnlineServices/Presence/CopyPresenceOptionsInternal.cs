using System;

namespace Epic.OnlineServices.Presence
{
	internal struct CopyPresenceOptionsInternal : ISettable<CopyPresenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref CopyPresenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
