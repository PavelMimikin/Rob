using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct PlayerStatInfoInternal : IGettable<PlayerStatInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private int m_CurrentValue;

		private int m_ThresholdValue;

		public void Get(out PlayerStatInfo other)
		{
			other = default(PlayerStatInfo);
		}
	}
}
