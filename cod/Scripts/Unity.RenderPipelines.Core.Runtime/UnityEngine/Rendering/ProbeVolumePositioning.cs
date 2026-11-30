using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	internal static class ProbeVolumePositioning
	{
		internal static Vector3[] m_Axes;

		internal static Vector3[] m_AABBCorners;

		public static bool OBBIntersect([In][IsReadOnly] ref ProbeReferenceVolume.Volume a, [In][IsReadOnly] ref ProbeReferenceVolume.Volume b)
		{
			return false;
		}

		public static bool OBBContains([In][IsReadOnly] ref ProbeReferenceVolume.Volume obb, Vector3 point)
		{
			return false;
		}

		public static bool OBBAABBIntersect([In][IsReadOnly] ref ProbeReferenceVolume.Volume a, [In][IsReadOnly] ref Bounds b, [In][IsReadOnly] ref Bounds aAABB)
		{
			return false;
		}

		private static Vector2 ProjectOBB([In][IsReadOnly] ref ProbeReferenceVolume.Volume a, Vector3 axis)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 ProjectAABB([In][IsReadOnly] ref Vector3[] corners, Vector3 axis)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
