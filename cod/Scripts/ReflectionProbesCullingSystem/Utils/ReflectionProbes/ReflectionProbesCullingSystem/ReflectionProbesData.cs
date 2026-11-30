namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem
{
	public struct ReflectionProbesData
	{
		public bool Enabled;

		public float DisableDistanceSq;

		public ReflectionProbesData(bool enabled, float disableDistanceSq)
		{
			Enabled = false;
			DisableDistanceSq = 0f;
		}
	}
}
