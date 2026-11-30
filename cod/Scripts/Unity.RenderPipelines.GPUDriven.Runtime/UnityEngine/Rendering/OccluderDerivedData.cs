using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	internal struct OccluderDerivedData
	{
		public Matrix4x4 viewProjMatrix;

		public Vector4 viewOriginWorldSpace;

		public Vector4 radialDirWorldSpace;

		public Vector4 facingDirWorldSpace;

		public static OccluderDerivedData FromParameters([In][IsReadOnly] ref OccluderSubviewUpdate occluderSubviewUpdate)
		{
			return default(OccluderDerivedData);
		}
	}
}
