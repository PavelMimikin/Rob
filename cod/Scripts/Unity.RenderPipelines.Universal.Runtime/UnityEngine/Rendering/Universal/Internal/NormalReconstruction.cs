using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.Universal.Internal
{
	public static class NormalReconstruction
	{
		private static readonly int s_NormalReconstructionMatrixID;

		private static Matrix4x4[] s_NormalReconstructionMatrix;

		public static void SetupProperties(CommandBuffer cmd, [In][IsReadOnly] ref CameraData cameraData)
		{
		}

		public static void SetupProperties(RasterCommandBuffer cmd, [In][IsReadOnly] ref CameraData cameraData)
		{
		}

		public static void SetupProperties(CommandBuffer cmd, UniversalCameraData cameraData)
		{
		}

		public static void SetupProperties(RasterCommandBuffer cmd, [In][IsReadOnly] ref UniversalCameraData cameraData)
		{
		}
	}
}
