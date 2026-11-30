using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public struct GetPositionTangentNormal : IJobParallelFor
	{
		[ReadOnly]
		public NativeSpline Spline;

		[WriteOnly]
		public NativeArray<float3> Positions;

		[WriteOnly]
		public NativeArray<float3> Tangents;

		[WriteOnly]
		public NativeArray<float3> Normals;

		public void Execute(int index)
		{
		}
	}
}
