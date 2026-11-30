using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct UserTokenInternal : IGettable<UserToken>
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_Token;

		public void Get(out UserToken other)
		{
			other = default(UserToken);
		}
	}
}
