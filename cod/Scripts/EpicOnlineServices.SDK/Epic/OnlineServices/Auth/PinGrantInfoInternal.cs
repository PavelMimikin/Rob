using System;

namespace Epic.OnlineServices.Auth
{
	internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_UserCode;

		private IntPtr m_VerificationURI;

		private int m_ExpiresIn;

		private IntPtr m_VerificationURIComplete;

		public void Get(out PinGrantInfo other)
		{
			other = default(PinGrantInfo);
		}
	}
}
