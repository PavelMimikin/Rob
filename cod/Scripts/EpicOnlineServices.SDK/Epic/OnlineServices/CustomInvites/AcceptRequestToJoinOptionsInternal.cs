using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct AcceptRequestToJoinOptionsInternal : ISettable<AcceptRequestToJoinOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref AcceptRequestToJoinOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
