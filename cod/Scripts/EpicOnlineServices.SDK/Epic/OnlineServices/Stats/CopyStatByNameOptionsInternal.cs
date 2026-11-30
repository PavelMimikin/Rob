using System;

namespace Epic.OnlineServices.Stats
{
	internal struct CopyStatByNameOptionsInternal : ISettable<CopyStatByNameOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_Name;

		public void Set(ref CopyStatByNameOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
