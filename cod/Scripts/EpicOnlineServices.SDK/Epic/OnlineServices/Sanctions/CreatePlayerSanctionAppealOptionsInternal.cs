using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct CreatePlayerSanctionAppealOptionsInternal : ISettable<CreatePlayerSanctionAppealOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private SanctionAppealReason m_Reason;

		private IntPtr m_ReferenceId;

		public void Set(ref CreatePlayerSanctionAppealOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
