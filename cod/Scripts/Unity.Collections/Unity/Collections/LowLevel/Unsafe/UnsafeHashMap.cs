using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Jobs;

namespace Unity.Collections.LowLevel.Unsafe
{
	[DebuggerTypeProxy(typeof(UnsafeHashMapDebuggerTypeProxy<, >))]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public struct UnsafeHashMap<TKey, TValue> : INativeDisposable, IDisposable, IEnumerable<KVPair<TKey, TValue>>, IEnumerable where TKey : struct, IEquatable<TKey> where TValue : struct
	{
		public struct Enumerator : IEnumerator<KVPair<TKey, TValue>>, IEnumerator, IDisposable
		{
			internal HashMapHelper<TKey>.Enumerator m_Enumerator;

			public KVPair<TKey, TValue> Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return default(KVPair<TKey, TValue>);
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public void Dispose()
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[]
		{
			typeof(int),
			typeof(int)
		})]
		public struct ReadOnly : IEnumerable<KVPair<TKey, TValue>>, IEnumerable
		{
			[NativeDisableUnsafePtrRestriction]
			internal HashMapHelper<TKey> m_Data;

			public bool IsCreated
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return false;
				}
			}

			public bool IsEmpty
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return false;
				}
			}

			public int Count
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return 0;
				}
			}

			public int Capacity
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return 0;
				}
			}

			public TValue this[TKey key]
			{
				[IsReadOnly]
				get
				{
					return default(TValue);
				}
			}

			internal ReadOnly(ref HashMapHelper<TKey> data)
			{
				m_Data = default(HashMapHelper<TKey>);
			}

			[IsReadOnly]
			public bool TryGetValue(TKey key, out TValue item)
			{
				item = default(TValue);
				return false;
			}

			[IsReadOnly]
			public bool ContainsKey(TKey key)
			{
				return false;
			}

			[IsReadOnly]
			public NativeArray<TKey> GetKeyArray(AllocatorManager.AllocatorHandle allocator)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<TKey>);
			}

			[IsReadOnly]
			public NativeArray<TValue> GetValueArray(AllocatorManager.AllocatorHandle allocator)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<TValue>);
			}

			[IsReadOnly]
			public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorManager.AllocatorHandle allocator)
			{
				return default(NativeKeyValueArrays<TKey, TValue>);
			}

			[IsReadOnly]
			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			IEnumerator<KVPair<TKey, TValue>> IEnumerable<KVPair<TKey, TValue>>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NativeDisableUnsafePtrRestriction]
		internal HashMapHelper<TKey> m_Data;

		public const int MaxCapacity = 536870912;

		public bool IsCreated
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public bool IsEmpty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public int Count
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public int Capacity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public TValue this[TKey key]
		{
			get
			{
				return default(TValue);
			}
			set
			{
			}
		}

		public UnsafeHashMap(int initialCapacity, AllocatorManager.AllocatorHandle allocator)
		{
			m_Data = default(HashMapHelper<TKey>);
		}

		public void Dispose()
		{
		}

		public JobHandle Dispose(JobHandle inputDeps)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void Clear()
		{
		}

		public bool TryAdd(TKey key, TValue item)
		{
			return false;
		}

		public void Add(TKey key, TValue item)
		{
		}

		public bool Remove(TKey key)
		{
			return false;
		}

		public bool TryGetValue(TKey key, out TValue item)
		{
			item = default(TValue);
			return false;
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public void TrimExcess()
		{
		}

		public NativeArray<TKey> GetKeyArray(AllocatorManager.AllocatorHandle allocator)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<TKey>);
		}

		public NativeArray<TValue> GetValueArray(AllocatorManager.AllocatorHandle allocator)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<TValue>);
		}

		public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorManager.AllocatorHandle allocator)
		{
			return default(NativeKeyValueArrays<TKey, TValue>);
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<KVPair<TKey, TValue>> IEnumerable<KVPair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public ReadOnly AsReadOnly()
		{
			return default(ReadOnly);
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void ThrowKeyNotPresent(TKey key)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void ThrowKeyAlreadyAdded(TKey key)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void ThrowAtMaxCapacity()
		{
		}
	}
}
