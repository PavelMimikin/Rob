namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem;

public struct ReflectionProbesData(bool enabled, float disableDistanceSq)
{
	public bool Enabled = false;

	public float DisableDistanceSq = 0f;
}
