using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>
	{
		private IntPtr m_ClientData;

		private IntPtr m_UserId;

		private IntPtr m_AchievementId;

		private long m_UnlockTime;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnAchievementsUnlockedCallbackV2Info other)
		{
			other = default(OnAchievementsUnlockedCallbackV2Info);
		}
	}
}
