using System;
using System.Collections.Generic;
using Cinemachine;
using Game.Global.UI.SkinCenter;
using Game.Rendering;
using Inputs;
using Models.Utils.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Utils.UiState;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterSceneView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		public class CameraData
		{
			[field: SerializeField]
			public SkinCenterCameraType Type { get; private set; }

			[field: Tooltip("Уровень горизонта. Уводит пол в альфу")]
			[field: SerializeField]
			public float TransparencyHorizonLevel { get; private set; }
		}

		[SerializeField]
		private CameraData[] _cameras;

		private LightRenderingMode _additionalLightsMode;

		private bool _additionalLightsShadows;

		private ShadowsQualityPreset _rememberedShadowsQualityPreset;

		private readonly Dictionary<SkinCenterCameraType, CameraData> _camerasData;

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public Volume Volume { get; private set; }

		[field: SerializeField]
		public SkinCenterSceneGroundView GroundView { get; private set; }

		[field: SerializeField]
		public CinemachineBrain CinemachineBrain { get; private set; }

		[field: SerializeField]
		public EnumStateElement<SkinCenterCameraType> StateByCameraType { get; private set; }

		[field: SerializeField]
		public EnumStateElement<SkinCenterVehicleCameraType> VehicleCameraType { get; private set; }

		[field: SerializeField]
		public EnumStateElement<DeviceId> StateByDevice { get; private set; }

		[field: SerializeField]
		public GameObject SelectMale { get; private set; }

		[field: SerializeField]
		public GameObject SelectFemale { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterZoomView CharacterZoom { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterZoomView WeaponZoom { get; private set; }

		[field: SerializeField]
		public SkinCenterWeaponZoomCamerasView WeaponZoomCameras { get; private set; }

		[field: SerializeField]
		public SkinCenterWeaponZoomCamerasView PackPreviewWeaponZoomCameras { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterZoomView PackPreviewWeaponZoom { get; private set; }

		[field: SerializeField]
		public SkinCenterWeaponZoomCamerasView BattlePassPreviewWeaponZoomCameras { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterZoomView BattlePassPreviewWeaponZoom { get; private set; }

		[field: SerializeField]
		public MeshRenderer[] GeoRenderers { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterView Male { get; private set; }

		[field: SerializeField]
		public SkinCenterCharacterView Female { get; private set; }

		[field: SerializeField]
		public Transform VehicleContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView VehicleRotateView { get; private set; }

		[field: SerializeField]
		public Transform WeaponContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView WeaponYawRotateView { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView WeaponRollRotateView { get; private set; }

		[field: SerializeField]
		public SkinCenterDelayedRotationResetView WeaponDelayedRotationResetView { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationConstrainView WeaponRollRotationConstrainView { get; private set; }

		[field: SerializeField]
		public Transform CryptoCoinsContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView CryptoCoinsRotateView { get; private set; }

		[field: SerializeField]
		public Transform CrateContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView CrateRotateView { get; private set; }

		[field: SerializeField]
		public Transform BattlePassSeasonContainer { get; private set; }

		[field: SerializeField]
		public ShadowsQualityPreset ShadowsQualityPreset { get; private set; }

		[Header("What does customization contain")]
		[field: SerializeField]
		public bool HasWeaponCustomization { get; private set; }

		[field: SerializeField]
		public bool HasCarCustomization { get; private set; }

		[field: SerializeField]
		public bool HasHelicopterCustomization { get; private set; }

		[field: SerializeField]
		public bool HasEmotionCustomization { get; private set; }

		[field: SerializeField]
		public bool HasCryptoCoinsCustomization { get; private set; }

		[field: SerializeField]
		public bool HasCrateCustomization { get; private set; }

		[field: SerializeField]
		public bool HasBattlePassSeason { get; private set; }

		public ReadOnlyDictionaryNonAlloc<SkinCenterCameraType, CameraData> CamerasData { get; private set; }

		private void Awake()
		{
		}

		public void SetShow(bool needShow)
		{
		}

		private void UpdateAdditionalLightAndShadowSettings(bool needShow)
		{
		}

		private void RememberSettings(UniversalRenderPipelineAsset asset)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
