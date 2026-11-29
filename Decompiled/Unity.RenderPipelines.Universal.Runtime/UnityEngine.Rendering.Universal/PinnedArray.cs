using System;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal;

internal struct PinnedArray<T> : IDisposable where T : struct
{
	public T[] managedArray = null;

	public GCHandle handle = default;

	public NativeArray<T> nativeArray = default;

	public int length => 0;

	public PinnedArray(int length)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
	}

	public void Dispose()
	{
	}
}
