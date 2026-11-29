using System;

namespace UnityEngine.Rendering;

[Serializable]
internal struct ProbeVolumeBakingProcessSettings
{
	internal enum SettingsVersion
	{
		Initial = 0,
		ThreadedVirtualOffset = 1,
		Max = 2,
		Current = ThreadedVirtualOffset
	}

	[SerializeField]
	private SettingsVersion m_Version = SettingsVersion.Initial;

	public ProbeDilationSettings dilationSettings = default;

	public VirtualOffsetSettings virtualOffsetSettings = default;

	internal static ProbeVolumeBakingProcessSettings Default => default;

	internal ProbeVolumeBakingProcessSettings(ProbeDilationSettings dilationSettings, VirtualOffsetSettings virtualOffsetSettings)
	{
	}

	internal void SetDefaults()
	{
	}

	internal void Upgrade()
	{
	}
}
