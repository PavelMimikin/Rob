using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.InputSystem.LowLevel;

public struct InputEventBuffer : IEnumerable<InputEventPtr>, IEnumerable, IDisposable, ICloneable
{
	private unsafe struct Enumerator(InputEventBuffer buffer) : IEnumerator<InputEventPtr>, IEnumerator, IDisposable
	{
		private unsafe readonly InputEvent* m_Buffer = null;

		private readonly int m_EventCount = 0;

		private unsafe InputEvent* m_CurrentEvent = null;

		private int m_CurrentIndex = 0;

		public InputEventPtr Current => default;

		object IEnumerator.Current => null;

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

	private NativeArray<byte> m_Buffer = default;

	private long m_SizeInBytes = 0L;

	private int m_EventCount = 0;

	private bool m_WeOwnTheBuffer = false;

	public int eventCount => 0;

	public long sizeInBytes => 0L;

	public long capacityInBytes => 0L;

	public NativeArray<byte> data
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public InputEventPtr bufferPtr => default;

	public unsafe InputEventBuffer(InputEvent* eventPtr, int eventCount, int sizeInBytes = -1, int capacityInBytes = -1)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}

	public InputEventBuffer(NativeArray<byte> buffer, int eventCount, int sizeInBytes = -1, bool transferNativeArrayOwnership = false)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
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
		return default;
	}

	object ICloneable.Clone()
	{
		return null;
	}
}
