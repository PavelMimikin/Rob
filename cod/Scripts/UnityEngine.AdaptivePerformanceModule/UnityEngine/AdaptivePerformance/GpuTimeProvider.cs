namespace UnityEngine.AdaptivePerformance
{
	internal class GpuTimeProvider
	{
		private FrameTiming[] m_FrameTiming;

		public float GpuFrameTime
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
