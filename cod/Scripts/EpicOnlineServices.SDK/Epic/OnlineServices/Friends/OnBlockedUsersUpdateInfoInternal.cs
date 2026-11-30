using System;

namespace Epic.OnlineServices.Friends
{
	internal struct OnBlockedUsersUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnBlockedUsersUpdateInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private int m_Blocked;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnBlockedUsersUpdateInfo other)
		{
			other = default(OnBlockedUsersUpdateInfo);
		}
	}
}
