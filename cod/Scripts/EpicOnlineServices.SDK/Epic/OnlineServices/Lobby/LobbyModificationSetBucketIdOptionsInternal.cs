using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationSetBucketIdOptionsInternal : ISettable<LobbyModificationSetBucketIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_BucketId;

		public void Set(ref LobbyModificationSetBucketIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
