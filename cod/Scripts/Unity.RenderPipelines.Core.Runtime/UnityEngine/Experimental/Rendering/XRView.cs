using System.Runtime.CompilerServices;

namespace UnityEngine.Experimental.Rendering
{
	[IsReadOnly]
	internal struct XRView
	{
		internal readonly Matrix4x4 projMatrix;

		internal readonly Matrix4x4 viewMatrix;

		internal readonly Matrix4x4 prevViewMatrix;

		internal readonly Rect viewport;

		internal readonly Mesh occlusionMesh;

		internal readonly Mesh visibleMesh;

		internal readonly int textureArraySlice;

		internal readonly Vector2 eyeCenterUV;

		internal readonly bool isPrevViewMatrixValid;

		internal XRView(Matrix4x4 projMatrix, Matrix4x4 viewMatrix, Matrix4x4 prevViewMatrix, bool isPrevViewMatrixValid, Rect viewport, Mesh occlusionMesh, Mesh visibleMesh, int textureArraySlice)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			this.projMatrix = default(Matrix4x4);
			this.viewMatrix = default(Matrix4x4);
			this.prevViewMatrix = default(Matrix4x4);
			this.viewport = default(Rect);
			this.occlusionMesh = null;
			this.visibleMesh = null;
			this.textureArraySlice = 0;
			eyeCenterUV = default(Vector2);
			this.isPrevViewMatrixValid = false;
		}

		private static Vector2 ComputeEyeCenterUV(Matrix4x4 proj)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
