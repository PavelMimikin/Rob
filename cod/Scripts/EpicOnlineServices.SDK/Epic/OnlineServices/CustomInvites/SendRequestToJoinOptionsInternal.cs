using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SendRequestToJoinOptionsInternal : ISettable<SendRequestToJoinOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref SendRequestToJoinOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
