using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateSendingOptionsInternal : ISettable<UpdateSendingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private RTCAudioStatus m_AudioStatus;

		public void Set(ref UpdateSendingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
