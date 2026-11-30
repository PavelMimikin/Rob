using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.LensFlareCullingSystem
{
	[RequireComponent(typeof(LensFlareComponentSRP))]
	public class LensFlareCullingView : MonoBehaviour
	{
		[SerializeField]
		private LensFlareCullingSettings _cullingSettings;

		private float _defaultIntensity;

		public LensFlareComponentSRP LensFlareComponent { get; private set; }

		public float DefaultIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public LensFlareSettingsData GetSettingsData(LensFlareCullingSettings defaultCullingSettings)
		{
			return default(LensFlareSettingsData);
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
