using UnityEngine;

namespace Utils.RealtimeLights
{
	public struct RealtimeLightData
	{
		public bool DontDisableWhenDisabledInSettings;

		public bool Enabled;

		public float DefaultIntensity;

		public float CurrentIntensity;

		public LightShadows DefaultShadows;

		public LightShadows CurrentShadows;

		public float DefaultShadowStrength;

		public float ShadowCurrentStrength;

		public RealtimeLightsSettingsData Settings;

		public RealtimeLightData(RealtimeLight realtimeLight, bool additionalLightsEnabled, RealtimeLightsSettings defaultSettings)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			DontDisableWhenDisabledInSettings = false;
			Enabled = false;
			DefaultIntensity = 0f;
			CurrentIntensity = 0f;
			DefaultShadows = (LightShadows)0;
			CurrentShadows = (LightShadows)0;
			DefaultShadowStrength = 0f;
			ShadowCurrentStrength = 0f;
			Settings = default(RealtimeLightsSettingsData);
		}
	}
}
