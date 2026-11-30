using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogGameRoundStartOptionsInternal : ISettable<LogGameRoundStartOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionIdentifier;

		private IntPtr m_LevelName;

		private IntPtr m_ModeName;

		private uint m_RoundTimeSeconds;

		private AntiCheatCommonGameRoundCompetitionType m_CompetitionType;

		public void Set(ref LogGameRoundStartOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
