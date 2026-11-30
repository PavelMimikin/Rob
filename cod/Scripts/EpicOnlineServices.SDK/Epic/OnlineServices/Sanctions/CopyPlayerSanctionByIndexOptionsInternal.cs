using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct CopyPlayerSanctionByIndexOptionsInternal : ISettable<CopyPlayerSanctionByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_SanctionIndex;

		public void Set(ref CopyPlayerSanctionByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
