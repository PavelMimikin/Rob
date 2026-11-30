using Unity.Collections;

namespace Utils.MeshTransformationTool
{
	public struct MeshIndices
	{
		public const int ShortStride = 1;

		public const int IntStride = 2;

		public const int ShortMask = 65535;

		public const int IntMask = -1;

		public NativeArray<ushort> IndicesData;

		public int Stride;

		public int Mask;

		public int Get(int atIndex)
		{
			return 0;
		}

		public void Set(int atIndex, int index)
		{
		}
	}
}
