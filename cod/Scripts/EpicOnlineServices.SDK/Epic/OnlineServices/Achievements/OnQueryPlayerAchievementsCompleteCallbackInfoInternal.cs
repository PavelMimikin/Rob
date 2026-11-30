using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct OnQueryPlayerAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryPlayerAchievementsCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnQueryPlayerAchievementsCompleteCallbackInfo other)
		{
			other = default(OnQueryPlayerAchievementsCompleteCallbackInfo);
		}
	}
}
