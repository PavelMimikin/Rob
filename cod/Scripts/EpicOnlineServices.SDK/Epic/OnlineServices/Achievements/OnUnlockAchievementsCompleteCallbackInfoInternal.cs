using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct OnUnlockAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnlockAchievementsCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_UserId;

		private uint m_AchievementsCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnUnlockAchievementsCompleteCallbackInfo other)
		{
			other = default(OnUnlockAchievementsCompleteCallbackInfo);
		}
	}
}
