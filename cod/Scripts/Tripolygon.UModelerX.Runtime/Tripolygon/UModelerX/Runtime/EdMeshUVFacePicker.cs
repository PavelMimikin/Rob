using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshUVFacePicker
	{
		private static EdMeshUVFacePicker uvFacePicker;

		private ComputeShader shader;

		private ComputeBuffer vertexBuffer;

		private ComputeBuffer trianglesBuffer;

		private ComputeBuffer resultBuffer;

		private ComputeBuffer resultCountBuffer;

		private int _kernel;

		private int dispatchCount;

		private static int maxGroupCount;

		public static EdMeshUVFacePicker Current
		{
			get
			{
				return null;
			}
		}

		public void Setup(Mesh mesh)
		{
		}

		public int[] Pick(Rect rect)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
