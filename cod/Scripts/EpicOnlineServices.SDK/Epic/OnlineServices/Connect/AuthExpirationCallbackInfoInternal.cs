using System;

namespace Epic.OnlineServices.Connect
{
	internal struct AuthExpirationCallbackInfoInternal : ICallbackInfoInternal, IGettable<AuthExpirationCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out AuthExpirationCallbackInfo other)
		{
			other = default(AuthExpirationCallbackInfo);
		}
	}
}
