using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Utils.SoftwareOcclusionCulling.Debugger
{
	[BurstCompile]
	public struct ConvertOcclusionBufferToTexture : IJob
	{
		[ReadOnly]
		public float CameraFarClipPlane;

		[ReadOnly]
		public float CameraNearClipPlane;

		[ReadOnly]
		public NativeArray<float> OcclusionBuffer;

		[WriteOnly]
		public NativeArray<Color32> Texture;

		public void Execute()
		{
		}
	}
}
