using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	internal struct SmallEntityIdArray : IDisposable
	{
		private FixedList32Bytes<EntityId> m_FixedArray;

		private UnsafeList<EntityId> m_List;

		private readonly bool m_IsEmbedded;

		public readonly int Length;

		public bool Valid
		{
			[IsReadOnly]
			get;
			private set; }

		public EntityId this[int index]
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(EntityId);
			}
			set
			{
			}
		}

		public SmallEntityIdArray(int length, Allocator allocator)
		{
			m_FixedArray = default(FixedList32Bytes<EntityId>);
			m_List = default(UnsafeList<EntityId>);
			m_IsEmbedded = false;
			Valid = false;
			Length = 0;
		}

		public void Dispose()
		{
		}
	}
}
