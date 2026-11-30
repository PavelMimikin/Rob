using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct QueryActivePlayerSanctionsOptionsInternal : ISettable<QueryActivePlayerSanctionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryActivePlayerSanctionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
