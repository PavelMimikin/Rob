using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct GetPlayerSanctionCountOptionsInternal : ISettable<GetPlayerSanctionCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref GetPlayerSanctionCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
