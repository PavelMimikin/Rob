using System;

namespace Epic.OnlineServices.Stats
{
	internal struct GetStatCountOptionsInternal : ISettable<GetStatCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref GetStatCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
