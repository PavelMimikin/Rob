namespace System.Buffers
{
	internal sealed class ArrayBufferWriter<T> : IBufferWriter<T>
	{
		private T[] _buffer;

		private int _index;

		public ReadOnlyMemory<T> WrittenMemory
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlyMemory<T>);
			}
		}

		public int WrittenCount
		{
			get
			{
				return 0;
			}
		}

		public int FreeCapacity
		{
			get
			{
				return 0;
			}
		}

		public void Clear()
		{
		}

		public void Advance(int count)
		{
		}

		public Memory<T> GetMemory(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		public Span<T> GetSpan(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		private void CheckAndResizeBuffer(int sizeHint)
		{
		}

		private static void ThrowInvalidOperationException_AdvancedTooFar(int capacity)
		{
		}

		private static void ThrowOutOfMemoryException(uint capacity)
		{
		}
	}
}
