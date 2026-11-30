using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AddNotifyAudioBeforeRenderOptionsInternal : ISettable<AddNotifyAudioBeforeRenderOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private int m_UnmixedAudio;

		public void Set(ref AddNotifyAudioBeforeRenderOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
