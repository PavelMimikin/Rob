namespace UnityEngine.AdaptivePerformance
{
	internal class CpuTimeProvider
	{
		private FrameTiming[] m_FrameTimings;

		public float CpuFrameTime
		{
			get
			{
				return 0f;
			}
		}

		protected virtual uint GetLatestTimings()
		{
			return 0u;
		}

		public void Measure()
		{
		}
	}
}
