using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct KickOptionsInternal : ISettable<KickOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RoomName;

		private IntPtr m_TargetUserId;

		public void Set(ref KickOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
