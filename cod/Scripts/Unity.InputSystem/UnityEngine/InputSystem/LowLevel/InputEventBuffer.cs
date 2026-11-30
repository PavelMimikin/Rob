using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.InputSystem.LowLevel
{
	public struct InputEventBuffer : IEnumerable<InputEventPtr>, IEnumerable, IDisposable, ICloneable
	{
		private struct Enumerator : IEnumerator<InputEventPtr>, IEnumerator, IDisposable
		{
			private unsafe readonly InputEvent* m_Buffer;

			private readonly int m_EventCount;

			private unsafe InputEvent* m_CurrentEvent;

			private int m_CurrentIndex;

			public InputEventPtr Current
			{
				get
				{
					return default(InputEventPtr);
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public unsafe Enumerator(InputEventBuffer buffer)
			{
				m_Buffer = null;
				m_EventCount = 0;
				m_CurrentEvent = null;
				m_CurrentIndex = 0;
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			public void Dispose()
			{
			}
		}

		public const long BufferSizeUnknown = -1L;

		private NativeArray<byte> m_Buffer;

		private long m_SizeInBytes;

		private int m_EventCount;

		private bool m_WeOwnTheBuffer;

		public int eventCount
		{
			get
			{
				return 0;
			}
		}

		public long sizeInBytes
		{
			get
			{
				return 0L;
			}
		}

		public long capacityInBytes
		{
			get
			{
				return 0L;
			}
		}

		public NativeArray<byte> data
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<byte>);
			}
		}

		public InputEventPtr bufferPtr
		{
			get
			{
				return default(InputEventPtr);
			}
		}

		public unsafe InputEventBuffer(InputEvent* eventPtr, int eventCount, int sizeInBytes = -1, int capacityInBytes = -1)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			m_Buffer = default(NativeArray<byte>);
			m_SizeInBytes = 0L;
			m_EventCount = 0;
			m_WeOwnTheBuffer = false;
		}

		public InputEventBuffer(NativeArray<byte> buffer, int eventCount, int sizeInBytes = -1, bool transferNativeArrayOwnership = false)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			m_Buffer = default(NativeArray<byte>);
			m_SizeInBytes = 0L;
			m_EventCount = 0;
			m_WeOwnTheBuffer = false;
		}

		public unsafe void AppendEvent(InputEvent* eventPtr, int capacityIncrementInBytes = 2048, Allocator allocator = (Allocator)4)
		{
		}

		public unsafe InputEvent* AllocateEvent(int sizeInBytes, int capacityIncrementInBytes = 2048, Allocator allocator = (Allocator)4)
		{
			return null;
		}

		public unsafe bool Contains(InputEvent* eventPtr)
		{
			return false;
		}

		public void Reset()
		{
		}

		internal unsafe void AdvanceToNextEvent(ref InputEvent* currentReadPos, ref InputEvent* currentWritePos, ref int numEventsRetainedInBuffer, ref int numRemainingEvents, bool leaveEventInBuffer)
		{
		}

		public IEnumerator<InputEventPtr> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public InputEventBuffer Clone()
		{
			return default(InputEventBuffer);
		}

		object ICloneable.Clone()
		{
			return null;
		}
	}
}
