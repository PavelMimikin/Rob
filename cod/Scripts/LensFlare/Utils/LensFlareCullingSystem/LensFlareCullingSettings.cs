using UnityEngine;

namespace Utils.LensFlareCullingSystem
{
	[CreateAssetMenu(fileName = "LensFlareSettings", menuName = "ScriptableObjects/LensFlare/LensFlareCullingSettings")]
	public class LensFlareCullingSettings : ScriptableObject
	{
		[SerializeField]
		private bool _isCullingNeeded;

		[SerializeField]
		private float _disableDistance;

		[SerializeField]
		private float _falloffStartDistance;

		public LensFlareSettingsData ToData()
		{
			return default(LensFlareSettingsData);
		}
	}
}
