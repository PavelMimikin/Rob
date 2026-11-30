using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowNativeProfileOptionsInternal : ISettable<ShowNativeProfileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref ShowNativeProfileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
