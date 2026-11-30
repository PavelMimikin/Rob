using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CopySessionHandleByUiEventIdOptionsInternal : ISettable<CopySessionHandleByUiEventIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_UiEventId;

		public void Set(ref CopySessionHandleByUiEventIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
