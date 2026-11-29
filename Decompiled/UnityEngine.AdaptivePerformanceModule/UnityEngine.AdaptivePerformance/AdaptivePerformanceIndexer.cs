using System.Collections.Generic;

namespace UnityEngine.AdaptivePerformance;

public class AdaptivePerformanceIndexer
{
	private List<AdaptivePerformanceScaler> m_UnappliedScalers;

	private List<AdaptivePerformanceScaler> m_AppliedScalers;

	private List<AdaptivePerformanceScaler> m_DisabledScalers;

	private ThermalStateTracker m_ThermalStateTracker;

	private PerformanceStateTracker m_PerformanceStateTracker;

	private AdaptivePerformanceScalerEfficiencyTracker m_ScalerEfficiencyTracker;

	private IAdaptivePerformanceSettings m_Settings;

	private const string m_FeatureName = "Indexer";

	public float TimeUntilNextAction { get; private set; }

	private StateAction ThermalAction { set; }

	public StateAction PerformanceAction { get; private set; }

	public void GetAppliedScalers(ref List<AdaptivePerformanceScaler> scalers)
	{
	}

	public void GetUnappliedScalers(ref List<AdaptivePerformanceScaler> scalers)
	{
	}

	public void GetDisabledScalers(ref List<AdaptivePerformanceScaler> scalers)
	{
	}

	public void UnapplyAllScalers()
	{
	}

	internal void UpdateOverrideLevel(AdaptivePerformanceScaler scaler)
	{
	}

	internal void AddScaler(AdaptivePerformanceScaler scaler)
	{
	}

	internal bool RemoveScaler(AdaptivePerformanceScaler scaler)
	{
		return false;
	}

	internal AdaptivePerformanceIndexer(ref IAdaptivePerformanceSettings settings, PerformanceStateTracker tracker)
	{
	}

	internal void Update()
	{
	}

	protected virtual float DeltaTime()
	{
		return 0f;
	}

	private void CollectProfilerStats()
	{
	}

	private void DeactivateDisabledScalers()
	{
	}

	private void ActivateEnabledScalers()
	{
	}

	private bool ApplyLowestCostScaler()
	{
		return false;
	}

	private void ApplyScaler(AdaptivePerformanceScaler scaler)
	{
	}

	private bool UnapplyHighestCostScaler()
	{
		return false;
	}

	private void UnapplyScaler(AdaptivePerformanceScaler scaler)
	{
	}
}
