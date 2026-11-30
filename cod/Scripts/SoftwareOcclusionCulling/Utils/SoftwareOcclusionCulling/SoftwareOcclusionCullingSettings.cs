using Unity.Mathematics;
using UnityEngine;

namespace Utils.SoftwareOcclusionCulling
{
	[CreateAssetMenu(fileName = "SoftwareOcclusionCullingSettings", menuName = "ScriptableObjects/SoftwareOcclusionCulling/Settings")]
	public class SoftwareOcclusionCullingSettings : ScriptableObject
	{
		internal const int BucketCountX = 8;

		internal const int BucketCountY = 4;

		[SerializeField]
		private bool _conservativeCullingMode;

		[SerializeField]
		private int2 _notConservativeBufferSize;

		[field: SerializeField]
		public int FirstBufferUsedForOcclusion { get; private set; }

		[field: SerializeField]
		public int SecondBufferUsedForOcclusion { get; private set; }

		[field: SerializeField]
		public int ThirdBufferUsedForOcclusion { get; private set; }

		[field: SerializeField]
		public int OcclusionBufferCount { get; private set; }

		[field: SerializeField]
		public float AlwaysShowRenderersInRadius { get; private set; }

		public int2 GetOcclusionBufferSize(int screenWidth, int screenHeight, out float2 viewportSize)
		{
			viewportSize = default(float2);
			return default(int2);
		}

		private static int RoundUpToMultiple(int value, int multiple)
		{
			return 0;
		}
	}
}
