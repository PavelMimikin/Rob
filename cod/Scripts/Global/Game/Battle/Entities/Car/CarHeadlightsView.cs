using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarHeadlightsView : MonoBehaviour
	{
		[Serializable]
		public class LampGroup
		{
			[SerializeField]
			public Material Material;

			private Material _materialInstance;

			[field: SerializeField]
			public float Intensity { get; private set; }

			[field: SerializeField]
			public List<Renderer> Renderers { get; private set; }

			public void Init()
			{
			}

			public void Clear()
			{
			}

			public void SetFloat(int nameID, float value)
			{
			}
		}

		private static readonly int PanelLightsProperty;

		private static readonly int LampIntensityProperty;

		private static readonly int LightMultiplayerProperty;

		private static readonly int EnableLight;

		private static readonly int StartFlashLightTime;

		[Tooltip("Сила света тормозных огней")]
		[SerializeField]
		private float _breakLight;

		[Tooltip("Сила света фонарей заднего хода")]
		[SerializeField]
		private float _reverseLight;

		[Tooltip("Сила света фонарей б/д света")]
		[SerializeField]
		private float _frontLight;

		[Tooltip("Сила света поворотников")]
		[SerializeField]
		private float _sideLight;

		[SerializeField]
		private CarMaterialView _carMaterialView;

		private Material _flashLightMaterialInstance;

		private float _brakeLightProgress;

		private bool _reverseLightIsOn;

		private bool _lightIsOn;

		private bool _flashlightsIsOn;

		private bool _isInitialized;

		[field: Tooltip("Проблесковые маячки")]
		[field: SerializeField]
		public List<Renderer> FlashLightMaterialMeshes { get; private set; }

		[field: Tooltip("Лампочки-поворотники")]
		[field: SerializeField]
		public List<LampGroup> SideLampMaterialMeshes { get; private set; }

		[field: Tooltip("Лампочки на фонари заднего хода")]
		[field: SerializeField]
		public List<LampGroup> ReverseLampMaterialMeshes { get; private set; }

		[field: Tooltip("Лампочки на тормозных огнях")]
		[field: SerializeField]
		public List<LampGroup> BrakeLampMaterialMeshes { get; private set; }

		[field: Tooltip("Лампочки на фары б/д света")]
		[field: SerializeField]
		public List<LampGroup> FrontLampMaterialMeshes { get; private set; }

		private void Awake()
		{
		}

		public void SetLightsOn(bool isOn, bool force)
		{
		}

		public void SetBrakeLightIntensity(float progress)
		{
		}

		public void SetReverseLight(bool isOn, bool force)
		{
		}

		public void SetFlashLight(bool isOn, bool force)
		{
		}

		public void Reset()
		{
		}

		private void ReInitializeEffectsProps()
		{
		}

		private void UpdateLightIntensity()
		{
		}

		private void UpdateFrontLampLight()
		{
		}

		private void UpdateSideLampLight()
		{
		}

		private void UpdateBrakeLampLight()
		{
		}

		private void UpdateReverseLampLight()
		{
		}

		private void UpdateFlashLight()
		{
		}

		private void RefreshFlashLightMaterialInstance()
		{
		}

		private static void InitLamps(List<LampGroup> lampGroups)
		{
		}

		private static void ClearLamps(List<LampGroup> lampGroups)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
