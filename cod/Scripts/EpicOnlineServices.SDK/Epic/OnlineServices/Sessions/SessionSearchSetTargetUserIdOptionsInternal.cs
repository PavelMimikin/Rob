using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchSetTargetUserIdOptionsInternal : ISettable<SessionSearchSetTargetUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref SessionSearchSetTargetUserIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
