using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Utils.SoftwareOcclusionCulling.Data
{
	public class OccludeesParticleSystems
	{
		public readonly List<Renderer> OccludeesRenderers;

		public NativeArray<bool> RenderersVisible;

		public OccludeesParticleSystems(List<Renderer> occludeesRenderers)
		{
		}

		public void Enable(NativeList<int> renderersIds)
		{
		}

		public void Disable(NativeList<int> renderersIds)
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
