using System;

namespace Epic.OnlineServices.Presence
{
	internal struct SetPresenceOptionsInternal : ISettable<SetPresenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_PresenceModificationHandle;

		public void Set(ref SetPresenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
