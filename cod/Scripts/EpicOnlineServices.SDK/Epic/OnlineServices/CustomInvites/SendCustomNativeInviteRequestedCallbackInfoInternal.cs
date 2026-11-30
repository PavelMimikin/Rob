using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SendCustomNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomNativeInviteRequestedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private ulong m_UiEventId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetNativeAccountType;

		private IntPtr m_TargetUserNativeAccountId;

		private IntPtr m_InviteId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SendCustomNativeInviteRequestedCallbackInfo other)
		{
			other = default(SendCustomNativeInviteRequestedCallbackInfo);
		}
	}
}
