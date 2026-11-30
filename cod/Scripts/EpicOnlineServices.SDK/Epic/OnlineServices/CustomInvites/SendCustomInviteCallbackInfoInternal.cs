using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SendCustomInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomInviteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserIds;

		private uint m_TargetUserIdsCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SendCustomInviteCallbackInfo other)
		{
			other = default(SendCustomInviteCallbackInfo);
		}
	}
}
