using System.Collections.Generic;
using System.Diagnostics;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.RealtimeLights
{
	public class RealtimeLightsController : MonoBehaviour, IRealtimeLightsController
	{
		private const int _maxLightsCount = 1024;

		[SerializeField]
		private RealtimeLightsSettings _settings;

		private Camera _camera;

		private JobHandle _jobHandle;

		private bool _jobsStarted;

		private bool _additionalLightsEnabled;

		private Dictionary<RealtimeLight, int> _realtimeLightToArrayId;

		private Dictionary<int, RealtimeLight> _arrayIdToRealtimeLight;

		private HashSet<RealtimeLight> _lightsIgnoringSettings;

		private NativeList<RealtimeLightData> _realtimeLightDatas;

		private TransformAccessArray _realtimeLightsTransforms;

		private NativeList<RealtimeLightChange> _lightChanges;

		private void Awake()
		{
		}

		public void Register(RealtimeLight realtimeLight)
		{
		}

		public void UnRegister(RealtimeLight realtimeLight)
		{
		}

		public void UpdateDefaultIntensity(RealtimeLight realtimeLight)
		{
		}

		public void ManualUpdate(bool additionalLightsEnabled)
		{
		}

		private void LateUpdate()
		{
		}

		private void SynchronizeLights()
		{
		}

		[Conditional("UNITY_EDITOR")]
		private void ActualizeLightsSettings()
		{
		}

		private void ApplyLightsSettings(bool additionalLightsEnabled)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
