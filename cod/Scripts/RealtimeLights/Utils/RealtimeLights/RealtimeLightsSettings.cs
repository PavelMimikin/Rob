using UnityEngine;

namespace Utils.RealtimeLights
{
	[CreateAssetMenu(fileName = "RealtimeLightsSettings", menuName = "ScriptableObjects/Light/RealtimeLightsSettings", order = 0)]
	public class RealtimeLightsSettings : ScriptableObject
	{
		public float DisableDistance;

		public float FalloffStartDistance;

		public float DisableShadowDistance;

		public float FalloffShadowStartDistance;

		public RealtimeLightsSettingsData ToData()
		{
			return default(RealtimeLightsSettingsData);
		}
	}
}
