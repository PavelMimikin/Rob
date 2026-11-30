using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct DefinitionInternal : IGettable<Definition>
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private IntPtr m_DisplayName;

		private IntPtr m_Description;

		private IntPtr m_LockedDisplayName;

		private IntPtr m_LockedDescription;

		private IntPtr m_HiddenDescription;

		private IntPtr m_CompletionDescription;

		private IntPtr m_UnlockedIconId;

		private IntPtr m_LockedIconId;

		private int m_IsHidden;

		private int m_StatThresholdsCount;

		private IntPtr m_StatThresholds;

		public void Get(out Definition other)
		{
			other = default(Definition);
		}
	}
}
