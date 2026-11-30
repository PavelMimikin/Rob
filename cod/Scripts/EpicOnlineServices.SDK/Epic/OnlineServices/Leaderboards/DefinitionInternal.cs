using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct DefinitionInternal : IGettable<Definition>
	{
		private int m_ApiVersion;

		private IntPtr m_LeaderboardId;

		private IntPtr m_StatName;

		private LeaderboardAggregation m_Aggregation;

		private long m_StartTime;

		private long m_EndTime;

		public void Get(out Definition other)
		{
			other = default(Definition);
		}
	}
}
