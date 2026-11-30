using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct OnCustomInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnCustomInviteAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		private IntPtr m_CustomInviteId;

		private IntPtr m_Payload;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnCustomInviteAcceptedCallbackInfo other)
		{
			other = default(OnCustomInviteAcceptedCallbackInfo);
		}
	}
}
