using System.Collections.Generic;
using Unity.Jobs;

namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct AsyncTerrainToMeshRequest
{
	private JobHandle m_JobHandle = default;

	private ComputeTerrainMeshJob m_Job = default;

	public bool done => false;

	internal AsyncTerrainToMeshRequest(ComputeTerrainMeshJob job, JobHandle jobHandle)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}

	public Mesh GetMesh()
	{
		return null;
	}

	public void WaitForCompletion()
	{
	}

	private List<int> TriangleIndicesWithoutHoles()
	{
		return null;
	}
}
