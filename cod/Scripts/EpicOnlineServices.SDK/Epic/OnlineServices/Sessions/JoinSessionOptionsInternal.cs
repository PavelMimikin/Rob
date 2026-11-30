using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct JoinSessionOptionsInternal : ISettable<JoinSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_SessionHandle;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		public void Set(ref JoinSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
