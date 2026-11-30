using System.Runtime.CompilerServices;
using Unity.Collections;

namespace Utils.MeshTransformationTool
{
	internal struct UVChannels<T> where T : struct
	{
		public NativeList<T> UV0s;

		public NativeList<T> UV1s;

		public NativeList<T> UV2s;

		public NativeList<T> UV3s;

		public NativeList<T> UV4s;

		public NativeList<T> UV5s;

		public NativeList<T> UV6s;

		public NativeList<T> UV7s;

		public NativeList<T> this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(NativeList<T>);
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
			}
		}

		public void Resize(int capacity)
		{
		}
	}
}
