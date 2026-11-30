using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct IsUserInSessionOptionsInternal : ISettable<IsUserInSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_TargetUserId;

		public void Set(ref IsUserInSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
