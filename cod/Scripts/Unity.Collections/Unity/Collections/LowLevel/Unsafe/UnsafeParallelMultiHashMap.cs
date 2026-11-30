using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Jobs;

namespace Unity.Collections.LowLevel.Unsafe
{
	[DebuggerTypeProxy(typeof(UnsafeParallelMultiHashMapDebuggerTypeProxy<, >))]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public struct UnsafeParallelMultiHashMap<TKey, TValue> : INativeDisposable, IDisposable, IEnumerable<KeyValue<TKey, TValue>>, IEnumerable where TKey : struct, IEquatable<TKey> where TValue : struct
	{
		public struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			internal UnsafeParallelMultiHashMap<TKey, TValue> hashmap;

			internal TKey key;

			internal bool isFirst;

			private TValue value;

			private NativeParallelMultiHashMapIterator<TKey> iterator;

			public TValue Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return default(TValue);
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

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[]
		{
			typeof(int),
			typeof(int)
		})]
		public struct ParallelWriter
		{
			[NativeDisableUnsafePtrRestriction]
			internal unsafe UnsafeParallelHashMapData* m_Buffer;

			[NativeSetThreadIndex]
			internal int m_ThreadIndex;

			public int Capacity
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return 0;
				}
			}

			public void Add(TKey key, TValue item)
			{
			}

			public void Add(TKey key, TValue item, int threadIndexOverride)
			{
			}
		}

		public struct KeyValueEnumerator : IEnumerator<KeyValue<TKey, TValue>>, IEnumerator, IDisposable
		{
			internal UnsafeParallelHashMapDataEnumerator m_Enumerator;

			public KeyValue<TKey, TValue> Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return default(KeyValue<TKey, TValue>);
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
		public struct ReadOnly : IEnumerable<KeyValue<TKey, TValue>>, IEnumerable
		{
			internal UnsafeParallelMultiHashMap<TKey, TValue> m_MultiHashMapData;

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

			public int Capacity
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return 0;
				}
			}

			internal ReadOnly(UnsafeParallelMultiHashMap<TKey, TValue> container)
			{
				m_MultiHashMapData = default(UnsafeParallelMultiHashMap<TKey, TValue>);
			}

			[IsReadOnly]
			public int Count()
			{
				return 0;
			}

			[IsReadOnly]
			public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it)
			{
				item = default(TValue);
				it = default(NativeParallelMultiHashMapIterator<TKey>);
				return false;
			}

			[IsReadOnly]
			public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it)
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

			public KeyValueEnumerator GetEnumerator()
			{
				return default(KeyValueEnumerator);
			}

			IEnumerator<KeyValue<TKey, TValue>> IEnumerable<KeyValue<TKey, TValue>>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NativeDisableUnsafePtrRestriction]
		internal unsafe UnsafeParallelHashMapData* m_Buffer;

		internal AllocatorManager.AllocatorHandle m_AllocatorLabel;

		public const int MaxCapacity = 1073741823;

		public bool IsEmpty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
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

		public bool IsCreated
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public unsafe UnsafeParallelMultiHashMap(int capacity, AllocatorManager.AllocatorHandle allocator)
		{
			m_Buffer = null;
			m_AllocatorLabel = default(AllocatorManager.AllocatorHandle);
		}

		[IsReadOnly]
		public int Count()
		{
			return 0;
		}

		public void Clear()
		{
		}

		public void Add(TKey key, TValue item)
		{
		}

		public int Remove(TKey key)
		{
			return 0;
		}

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
		public void Remove<TValueEQ>(TKey key, TValueEQ value) where TValueEQ : struct, IEquatable<TValueEQ>
		{
		}

		public void Remove(NativeParallelMultiHashMapIterator<TKey> it)
		{
		}

		[IsReadOnly]
		public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it)
		{
			item = default(TValue);
			it = default(NativeParallelMultiHashMapIterator<TKey>);
			return false;
		}

		[IsReadOnly]
		public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it)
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
		public int CountValuesForKey(TKey key)
		{
			return 0;
		}

		public bool SetValue(TValue item, NativeParallelMultiHashMapIterator<TKey> it)
		{
			return false;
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

		public Enumerator GetValuesForKey(TKey key)
		{
			return default(Enumerator);
		}

		public ParallelWriter AsParallelWriter()
		{
			return default(ParallelWriter);
		}

		public KeyValueEnumerator GetEnumerator()
		{
			return default(KeyValueEnumerator);
		}

		IEnumerator<KeyValue<TKey, TValue>> IEnumerable<KeyValue<TKey, TValue>>.GetEnumerator()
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
	}
}
