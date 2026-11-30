namespace System.Reflection.Internal
{
	internal sealed class NativeHeapMemoryBlock : System.Reflection.Internal.AbstractMemoryBlock
	{
		private sealed class DisposableData : System.Reflection.Internal.CriticalDisposableObject
		{
			private IntPtr _pointer;

			public unsafe byte* Pointer
			{
				get
				{
					return null;
				}
			}

			public DisposableData(int size)
			{
			}

			protected override void Release()
			{
			}
		}

		private readonly DisposableData _data;

		private readonly int _size;

		public unsafe override byte* Pointer
		{
			get
			{
				return null;
			}
		}

		public override int Size
		{
			get
			{
				return 0;
			}
		}

		internal NativeHeapMemoryBlock(int size)
		{
		}

		public override void Dispose()
		{
		}
	}
}
