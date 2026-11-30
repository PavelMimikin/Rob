using System;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal struct PinnedArray<T> : IDisposable where T : struct
	{
		public T[] managedArray;

		public GCHandle handle;

		public NativeArray<T> nativeArray;

		public int length
		{
			get
			{
				return 0;
			}
		}

		public PinnedArray(int length)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			managedArray = null;
			handle = default(GCHandle);
			nativeArray = default(NativeArray<T>);
		}

		public void Dispose()
		{
		}
	}
}
