using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct DefinitionV2Internal : IGettable<DefinitionV2>
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private IntPtr m_UnlockedDisplayName;

		private IntPtr m_UnlockedDescription;

		private IntPtr m_LockedDisplayName;

		private IntPtr m_LockedDescription;

		private IntPtr m_FlavorText;

		private IntPtr m_UnlockedIconURL;

		private IntPtr m_LockedIconURL;

		private int m_IsHidden;

		private uint m_StatThresholdsCount;

		private IntPtr m_StatThresholds;

		public void Get(out DefinitionV2 other)
		{
			other = default(DefinitionV2);
		}
	}
}
