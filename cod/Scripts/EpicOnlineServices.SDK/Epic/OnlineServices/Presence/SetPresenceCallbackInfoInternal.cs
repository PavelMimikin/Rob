using System;

namespace Epic.OnlineServices.Presence
{
	internal struct SetPresenceCallbackInfoInternal : ICallbackInfoInternal, IGettable<SetPresenceCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private Result m_RichPresenceResultCode;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SetPresenceCallbackInfo other)
		{
			other = default(SetPresenceCallbackInfo);
		}
	}
}
