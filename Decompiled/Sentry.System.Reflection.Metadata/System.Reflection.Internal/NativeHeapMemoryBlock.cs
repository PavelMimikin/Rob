namespace System.Reflection.Internal;

internal sealed class NativeHeapMemoryBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private IntPtr _pointer;

		public unsafe byte* Pointer => null;

		public DisposableData(int size)
		{
		}

		protected override void Release()
		{
		}
	}

	private readonly DisposableData _data;

	private readonly int _size;

	public unsafe override byte* Pointer => null;

	public override int Size => 0;

	internal NativeHeapMemoryBlock(int size)
	{
	}

	public override void Dispose()
	{
	}
}
