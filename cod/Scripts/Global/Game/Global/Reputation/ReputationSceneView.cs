using System;
using System.Collections.Generic;
using Cinemachine;
using Game.Rendering;
using Inputs;
using Models.Utils.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Utils.UiState;

namespace Game.Global.Reputation
{
	public class ReputationSceneView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		public class CameraData
		{
			[field: SerializeField]
			public ReputationCameraType Type { get; private set; }

			[field: Tooltip("Уровень горизонта. Уводит пол в альфу")]
			[field: SerializeField]
			public float TransparencyHorizonLevel { get; private set; }
		}

		[SerializeField]
		private CameraData[] _cameras;

		private LightRenderingMode _additionalLightsMode;

		private bool _additionalLightsShadows;

		private ShadowsQualityPreset _rememberedShadowsQualityPreset;

		private readonly Dictionary<ReputationCameraType, CameraData> _camerasData;

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public Volume Volume { get; private set; }

		[field: SerializeField]
		public CinemachineBrain CinemachineBrain { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ReputationCameraType> StateByCameraType { get; private set; }

		[field: SerializeField]
		public EnumStateElement<DeviceId> StateByDevice { get; private set; }

		[field: SerializeField]
		public GameObject SelectMale { get; private set; }

		[field: SerializeField]
		public GameObject SelectFemale { get; private set; }

		[field: SerializeField]
		public ReputationCharacterZoomView CharacterZoom { get; private set; }

		[field: SerializeField]
		public ReputationCharacterView Male { get; private set; }

		[field: SerializeField]
		public ReputationCharacterView Female { get; private set; }

		[field: SerializeField]
		public Transform CarParent { get; private set; }

		[field: SerializeField]
		public Transform HelicopterParent { get; private set; }

		[field: SerializeField]
		public ShadowsQualityPreset ShadowsQualityPreset { get; private set; }

		public ReadOnlyDictionaryNonAlloc<ReputationCameraType, CameraData> CamerasData { get; private set; }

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
