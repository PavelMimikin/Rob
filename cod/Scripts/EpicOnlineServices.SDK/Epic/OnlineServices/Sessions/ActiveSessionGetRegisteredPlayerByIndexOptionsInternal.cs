using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct ActiveSessionGetRegisteredPlayerByIndexOptionsInternal : ISettable<ActiveSessionGetRegisteredPlayerByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_PlayerIndex;

		public void Set(ref ActiveSessionGetRegisteredPlayerByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
