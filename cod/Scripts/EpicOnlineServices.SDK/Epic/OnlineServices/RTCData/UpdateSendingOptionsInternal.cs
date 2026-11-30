using System;

namespace Epic.OnlineServices.RTCData
{
	internal struct UpdateSendingOptionsInternal : ISettable<UpdateSendingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private int m_DataEnabled;

		public void Set(ref UpdateSendingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
