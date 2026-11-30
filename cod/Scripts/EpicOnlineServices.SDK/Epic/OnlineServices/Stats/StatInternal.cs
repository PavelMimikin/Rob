using System;

namespace Epic.OnlineServices.Stats
{
	internal struct StatInternal : IGettable<Stat>
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private long m_StartTime;

		private long m_EndTime;

		private int m_Value;

		public void Get(out Stat other)
		{
			other = default(Stat);
		}
	}
}
