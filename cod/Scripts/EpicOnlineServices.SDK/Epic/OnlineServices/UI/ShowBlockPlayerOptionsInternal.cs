using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowBlockPlayerOptionsInternal : ISettable<ShowBlockPlayerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref ShowBlockPlayerOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
