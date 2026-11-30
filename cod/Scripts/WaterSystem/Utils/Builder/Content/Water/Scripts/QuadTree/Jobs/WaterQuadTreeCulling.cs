using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree.Jobs
{
	[BurstCompile]
	public struct WaterQuadTreeCulling : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int> QuadTreeRootNodesIds;

		[ReadOnly]
		public NativeArray<WaterQuadTreeNode> QuadTreeNodes;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public NativeArray<float> NodeSwitchSquareDistances;

		[ReadOnly]
		public NativeArray<Vector3> NodeScales;

		[ReadOnly]
		public NativeArray<Plane> Planes;

		[ReadOnly]
		public int MaxDeepness;

		[WriteOnly]
		public NativeList<WaterQuadTreeNodeRenderData>.ParallelWriter RenderData;

		public void Execute(int index)
		{
		}

		private void AddNodesToRender(WaterQuadTreeNode node)
		{
		}
	}
}
