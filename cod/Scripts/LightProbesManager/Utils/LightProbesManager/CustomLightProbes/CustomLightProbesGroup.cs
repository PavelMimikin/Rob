using Unity.Mathematics;
using UnityEngine;

namespace Utils.LightProbesManager.CustomLightProbes
{
	[ExecuteAlways]
	public class CustomLightProbesGroup : MonoBehaviour
	{
		private float3 _lastPosition;

		[field: SerializeField]
		public LightProbeGroup LightProbeGroup { get; set; }

		[field: SerializeField]
		public CustomLightProbesData CustomLightProbesData { get; set; }

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}
	}
}
