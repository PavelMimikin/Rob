using System;

namespace Epic.OnlineServices.Presence
{
	internal struct CreatePresenceModificationOptionsInternal : ISettable<CreatePresenceModificationOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref CreatePresenceModificationOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
