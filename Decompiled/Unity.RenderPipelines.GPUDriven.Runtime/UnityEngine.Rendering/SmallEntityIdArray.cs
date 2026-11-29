using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering;

internal struct SmallEntityIdArray : IDisposable
{
	private FixedList32Bytes<EntityId> m_FixedArray = default;

	private UnsafeList<EntityId> m_List = default;

	private readonly bool m_IsEmbedded = false;

	public readonly int Length = 0;

	public bool Valid { get; private set; } = false;

	public EntityId this[int index]
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
		set
		{
		}
	}

	public SmallEntityIdArray(int length, Allocator allocator)
	{
	}

	public void Dispose()
	{
	}
}
