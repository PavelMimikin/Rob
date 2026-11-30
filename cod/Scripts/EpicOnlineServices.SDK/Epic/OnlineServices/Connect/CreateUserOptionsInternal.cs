using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ContinuanceToken;

		public void Set(ref CreateUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
