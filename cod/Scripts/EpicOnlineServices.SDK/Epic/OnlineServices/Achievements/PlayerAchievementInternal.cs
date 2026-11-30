using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private double m_Progress;

		private long m_UnlockTime;

		private int m_StatInfoCount;

		private IntPtr m_StatInfo;

		private IntPtr m_DisplayName;

		private IntPtr m_Description;

		private IntPtr m_IconURL;

		private IntPtr m_FlavorText;

		public void Get(out PlayerAchievement other)
		{
			other = default(PlayerAchievement);
		}
	}
}
