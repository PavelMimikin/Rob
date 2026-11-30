using System.Collections.Generic;
using Unity.Jobs;

namespace UnityEngine.Rendering.UnifiedRayTracing
{
	internal struct AsyncTerrainToMeshRequest
	{
		private JobHandle m_JobHandle;

		private ComputeTerrainMeshJob m_Job;

		public bool done
		{
			get
			{
				return false;
			}
		}

		internal AsyncTerrainToMeshRequest(ComputeTerrainMeshJob job, JobHandle jobHandle)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			m_JobHandle = default(JobHandle);
			m_Job = default(ComputeTerrainMeshJob);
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
}
