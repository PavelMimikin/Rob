using System;

namespace Epic.OnlineServices.Friends
{
	internal struct GetStatusOptionsInternal : ISettable<GetStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref GetStatusOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
