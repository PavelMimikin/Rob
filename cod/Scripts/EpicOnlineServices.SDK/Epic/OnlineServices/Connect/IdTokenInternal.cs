using System;

namespace Epic.OnlineServices.Connect
{
	internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_JsonWebToken;

		public void Get(out IdToken other)
		{
			other = default(IdToken);
		}

		public void Set(ref IdToken other)
		{
		}

		public void Dispose()
		{
		}
	}
}
