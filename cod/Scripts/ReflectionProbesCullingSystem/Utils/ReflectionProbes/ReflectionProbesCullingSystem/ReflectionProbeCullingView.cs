using UnityEngine;

namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem
{
	[RequireComponent(typeof(ReflectionProbe))]
	public class ReflectionProbeCullingView : MonoBehaviour
	{
		[SerializeField]
		private ReflectionProbesCullingSettings _cullingSettings;

		private ReflectionProbesCullingController _cullingController;

		[field: SerializeField]
		public ReflectionProbe ReflectionProbe { get; private set; }

		public float GetDisableDistanceSq(ReflectionProbesCullingSettings defaultCullingSettings)
		{
			return 0f;
		}

		private void Reset()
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
