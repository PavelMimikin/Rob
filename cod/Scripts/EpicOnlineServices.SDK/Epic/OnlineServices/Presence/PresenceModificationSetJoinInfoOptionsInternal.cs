using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationSetJoinInfoOptionsInternal : ISettable<PresenceModificationSetJoinInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_JoinInfo;

		public void Set(ref PresenceModificationSetJoinInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
