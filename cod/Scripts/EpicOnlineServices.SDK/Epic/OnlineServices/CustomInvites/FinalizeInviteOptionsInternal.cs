using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct FinalizeInviteOptionsInternal : ISettable<FinalizeInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		private IntPtr m_CustomInviteId;

		private Result m_ProcessingResult;

		public void Set(ref FinalizeInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
