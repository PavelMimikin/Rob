using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshEdgePicker
	{
		private static EdMeshEdgePicker edgePicker;

		private ComputeShader shader;

		private ComputeBuffer vertexBuffer;

		private ComputeBuffer resultBuffer;

		private ComputeBuffer resultCountBuffer;

		private int _kernel;

		private int dispatchCount;

		private static int maxGroupCount;

		public static EdMeshEdgePicker Current
		{
			get
			{
				return null;
			}
		}

		public void Setup(Vector3[] vertex)
		{
		}

		public int[] Pick(Camera camera, Matrix4x4 localToWorldMatrix, Rect rect)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
