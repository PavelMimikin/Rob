using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.LensFlareCullingSystem
{
	public class LensFlareController : MonoBehaviour
	{
		private const int _maxCount = 1024;

		[SerializeField]
		private LensFlareCullingSettings _defaultCullingSettings;

		private Camera _camera;

		private JobHandle _jobHandle;

		private bool _jobsStarted;

		private static LensFlareController _instance;

		private bool _alreadyInitialized;

		private Dictionary<LensFlareCullingView, int> _lensFlareToArrayId;

		private Dictionary<int, LensFlareCullingView> _arrayIdToLensFlare;

		private NativeList<LensFlareData> _lensFlareDatas;

		private TransformAccessArray _lensFlareTransforms;

		private NativeList<LensFlareChange> _lensFlareChanges;

		public static LensFlareController Instance
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		public void Register(LensFlareCullingView lensFlareCullingView)
		{
		}

		public void UnRegister(LensFlareCullingView lensFlareCullingView)
		{
		}

		public void UpdateDefaultIntensity(LensFlareCullingView lensFlareCullingView)
		{
		}

		public void ManualUpdate()
		{
		}

		private void ActualizeLensFlareDistances()
		{
		}

		private void LateUpdate()
		{
		}

		private void ApplyLensFlareChanges()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
