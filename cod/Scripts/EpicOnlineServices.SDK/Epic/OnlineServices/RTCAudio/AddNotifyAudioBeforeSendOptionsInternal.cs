using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AddNotifyAudioBeforeSendOptionsInternal : ISettable<AddNotifyAudioBeforeSendOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyAudioBeforeSendOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
