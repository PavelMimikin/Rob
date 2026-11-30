using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CreateSessionSearchOptionsInternal : ISettable<CreateSessionSearchOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxSearchResults;

		public void Set(ref CreateSessionSearchOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
