using System;

namespace Epic.OnlineServices.Presence
{
	internal struct GetJoinInfoOptionsInternal : ISettable<GetJoinInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref GetJoinInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
