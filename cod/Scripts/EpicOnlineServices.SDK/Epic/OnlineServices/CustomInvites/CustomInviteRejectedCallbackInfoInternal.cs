using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct CustomInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<CustomInviteRejectedCallbackInfo>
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

		public void Get(out CustomInviteRejectedCallbackInfo other)
		{
			other = default(CustomInviteRejectedCallbackInfo);
		}
	}
}
