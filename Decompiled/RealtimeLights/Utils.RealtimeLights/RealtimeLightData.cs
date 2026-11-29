using UnityEngine;

namespace Utils.RealtimeLights;

public struct RealtimeLightData(RealtimeLight realtimeLight, bool additionalLightsEnabled, RealtimeLightsSettings defaultSettings)
{
	public bool DontDisableWhenDisabledInSettings = false;

	public bool Enabled = false;

	public float DefaultIntensity = 0f;

	public float CurrentIntensity = 0f;

	public LightShadows DefaultShadows = (LightShadows)0;

	public LightShadows CurrentShadows = (LightShadows)0;

	public float DefaultShadowStrength = 0f;

	public float ShadowCurrentStrength = 0f;

	public RealtimeLightsSettingsData Settings = default;
}
