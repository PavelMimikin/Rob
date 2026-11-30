using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SendCustomInviteOptionsInternal : ISettable<SendCustomInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserIds;

		private uint m_TargetUserIdsCount;

		public void Set(ref SendCustomInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
