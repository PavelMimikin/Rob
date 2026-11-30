using System.Runtime.CompilerServices;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal struct URPLightShadowCullingInfos
	{
		public NativeArray<ShadowSliceData> slices;

		public uint slicesValidMask;

		[IsReadOnly]
		public bool IsSliceValid(int i)
		{
			return false;
		}
	}
}
