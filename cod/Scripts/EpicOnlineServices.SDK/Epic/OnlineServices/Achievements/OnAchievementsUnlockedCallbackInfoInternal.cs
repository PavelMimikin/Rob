using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_UserId;

		private uint m_AchievementsCount;

		private IntPtr m_AchievementIds;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnAchievementsUnlockedCallbackInfo other)
		{
			other = default(OnAchievementsUnlockedCallbackInfo);
		}
	}
}
