using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem
{
	public class ReflectionProbesCullingController : MonoBehaviour
	{
		private const int _maxCount = 64;

		[SerializeField]
		private ReflectionProbesCullingSettings _defaultCullingSettings;

		private Camera _camera;

		private JobHandle _jobHandle;

		private bool _jobsStarted;

		private static ReflectionProbesCullingController _instance;

		private bool _alreadyInitialized;

		private Dictionary<ReflectionProbeCullingView, int> _reflectionProbeToArrayId;

		private Dictionary<int, ReflectionProbeCullingView> _arrayIdToReflectionProbe;

		private NativeList<ReflectionProbesData> _reflectionProbesDatas;

		private TransformAccessArray _reflectionProbesTransforms;

		private NativeList<ReflectionProbeChange> _reflectionProbesChanges;

		public static ReflectionProbesCullingController Instance
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		public void Register(ReflectionProbeCullingView reflectionProbeCullingView)
		{
		}

		public void UnRegister(ReflectionProbeCullingView reflectionProbeCullingView)
		{
		}

		public void ManualUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		private void ActualizeReflectionProbeDistances()
		{
		}

		private void ApplyReflectionProbesChanges()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
