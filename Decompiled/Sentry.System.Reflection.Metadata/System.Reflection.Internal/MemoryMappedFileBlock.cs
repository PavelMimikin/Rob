using System.Runtime.InteropServices;

namespace System.Reflection.Internal;

internal sealed class MemoryMappedFileBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private IDisposable _accessor;

		private SafeBuffer _safeBuffer;

		private unsafe byte* _pointer;

		public unsafe byte* Pointer => null;

		public DisposableData(IDisposable accessor, SafeBuffer safeBuffer, long offset)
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

	internal MemoryMappedFileBlock(IDisposable accessor, SafeBuffer safeBuffer, long offset, int size)
	{
	}

	public override void Dispose()
	{
	}
}
