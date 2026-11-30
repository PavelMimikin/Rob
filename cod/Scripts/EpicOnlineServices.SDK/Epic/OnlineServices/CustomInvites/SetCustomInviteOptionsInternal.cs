using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SetCustomInviteOptionsInternal : ISettable<SetCustomInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Payload;

		public void Set(ref SetCustomInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
