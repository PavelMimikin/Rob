using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.MeshTransformationTool
{
	[BurstCompile]
	internal struct CutoutJob : IJob
	{
		[ReadOnly]
		public NativeArray<Obb> Obbs;

		[ReadOnly]
		public MeshData Source;

		[ReadOnly]
		public NativeArray<VertexAttributeDescriptor> Attributes;

		public MeshData Destination;

		private int _sourceVertexCount;

		private int _sourceIndexCount;

		public void Execute()
		{
		}
	}
}
