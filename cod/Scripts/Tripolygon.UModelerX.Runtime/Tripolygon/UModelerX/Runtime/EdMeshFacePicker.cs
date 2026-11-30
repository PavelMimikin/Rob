using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshFacePicker
	{
		private static EdMeshFacePicker facePicker;

		private EdBuildVersion buildVersion;

		private ComputeShader shader;

		private ComputeBuffer vertexBuffer;

		private ComputeBuffer trianglesBuffer;

		private ComputeBuffer extraBuffer;

		private ComputeBuffer resultBuffer;

		private ComputeBuffer resultCountBuffer;

		private int _kernel;

		private int dispatchCount;

		private static int maxGroupCount;

		public static EdMeshFacePicker Current
		{
			get
			{
				return null;
			}
		}

		public void Setup(IElemPickerMethods pickerMethods)
		{
		}

		public int[] Pick(Camera camera, Matrix4x4 localToWorldMatrix, Rect rect, bool backfaceSelect)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
