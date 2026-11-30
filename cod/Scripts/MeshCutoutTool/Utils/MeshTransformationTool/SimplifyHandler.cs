using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.MeshTransformationTool.Simplify;

namespace Utils.MeshTransformationTool
{
	internal class SimplifyHandler
	{
		private SimplifyJob _simplifyJob;

		private readonly VertexAttributeDescriptor[] _attributes;

		internal JobHandle StartProcess(ref DelayedSimplifyJobContainer container)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		private int BuildUVMask(VertexAttributeDescriptor[] descriptors)
		{
			return 0;
		}

		public void FinishProcess(ref DelayedSimplifyJobContainer container)
		{
		}

		public Mesh FinishMesh(ref DelayedSimplifyJobContainer container)
		{
			return null;
		}
	}
}
