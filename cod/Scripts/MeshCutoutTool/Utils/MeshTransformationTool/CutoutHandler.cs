using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.MeshTransformationTool
{
	internal class CutoutHandler
	{
		private CutoutJob _cutoutJob;

		private readonly VertexAttributeDescriptor[] _vertexAttributeDescriptors;

		public JobHandle StartProcess(ref DelayedCutoutJobContainer container)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public Mesh FinishMesh(ref DelayedCutoutJobContainer container)
		{
			return null;
		}

		public void FinishProcess(ref DelayedCutoutJobContainer container)
		{
		}
	}
}
