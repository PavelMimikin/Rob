using System;

namespace Epic.OnlineServices.KWS
{
	internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_DateOfBirth;

		private IntPtr m_ParentEmail;

		public void Set(ref CreateUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
