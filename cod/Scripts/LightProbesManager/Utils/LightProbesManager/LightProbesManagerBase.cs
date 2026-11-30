using Unity.Jobs;
using UnityEngine;
using Utils.Geometry;
using Utils.LightProbesManager.CustomLightProbes;
using Utils.LightProbesManager.Jobs;

namespace Utils.LightProbesManager
{
	public abstract class LightProbesManagerBase : MonoBehaviour
	{
		private const float _minimalDistanceSqForUpdate = 0.0001f;

		private const int _initialLightProbesReceiversCapacity = 512;

		private static LightProbesManagerBase _instance;

		[SerializeField]
		protected OrientedBoundingBoxData[] _roomsOBBsDatas;

		[SerializeField]
		private bool _debugUsingGizmos;

		protected LightProbesManagerData _data;

		protected LightProbesManagerDataCustomLightProbes _dataCustomLightProbes;

		protected Camera _camera;

		protected CameraPlanes _cameraPlanes;

		protected JobHandle _jobHandle;

		private bool _jobsStarted;

		private LightProbeData? _lightProbesManagerSceneAmbientProbe;

		private bool _alreadyInitialized;

		protected abstract LightProbesManagerData Data { get; }

		protected abstract LightProbesManagerDataCustomLightProbes DataCustomLightProbes { get; }

		protected abstract CameraPlanes CameraPlanes { get; }

		public static LightProbesManagerBase GetInstance(GameObject go)
		{
			return null;
		}

		public static LightProbesManagerBase GetInstanceWithoutSearch()
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void ResetInstance()
		{
		}

		protected abstract bool MaterialSettingsDebugSupport();

		public virtual void Register(LightProbeReceiver lightProbeReceiver)
		{
		}

		public virtual void Unregister(LightProbeReceiver lightProbeReceiver)
		{
		}

		public virtual void Register(CustomLightProbesGroup lightProbesGroup)
		{
		}

		public virtual void Unregister(CustomLightProbesGroup lightProbesGroup)
		{
		}

		protected virtual void Initialize()
		{
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Update()
		{
		}

		protected virtual void LateUpdate()
		{
		}

		protected virtual void OnDrawGizmos()
		{
		}

		private bool TryGetAmbientProbe(out LightProbeData lightProbeData)
		{
			lightProbeData = default(LightProbeData);
			return false;
		}

		private void SynchronizeLightProbeChanges()
		{
		}

		private void ApplyLightProbeChanges()
		{
		}

		private void ApplyLightProbeChange(LightProbeReceiver lightProbeReceiver, int arrayId, LightProbeChange lightProbeChange)
		{
		}

		private void ActualizeAnchorPositionLocals()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
