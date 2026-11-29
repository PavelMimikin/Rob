using System;

namespace UnityEngine.AdaptivePerformance;

[Serializable]
public class AdaptivePerformanceIndexerSettings
{
	private const string m_FeatureName = "Indexer";

	[Tooltip("Active")]
	[SerializeField]
	private bool m_Active;

	[Min(0f)]
	[Tooltip("Thermal Action Delay")]
	[SerializeField]
	private float m_ThermalActionDelay;

	[Min(0f)]
	[Tooltip("Performance Action Delay")]
	[SerializeField]
	private float m_PerformanceActionDelay;

	public bool active => false;

	public float thermalActionDelay => 0f;

	public float performanceActionDelay => 0f;
}
