using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net
{
	[StructLayout(LayoutKind.Auto)]
	internal struct ArrayBuffer : IDisposable
	{
		private readonly bool _usePool;

		private byte[] _bytes;

		private int _activeStart;

		private int _availableStart;

		public int ActiveLength
		{
			get
			{
				return 0;
			}
		}

		public Span<byte> ActiveSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<byte>);
			}
		}

		public int AvailableLength
		{
			get
			{
				return 0;
			}
		}

		public Span<byte> AvailableSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<byte>);
			}
		}

		public Memory<byte> AvailableMemory
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Memory<byte>);
			}
		}

		public ArrayBuffer(int initialSize, bool usePool = false)
		{
			_usePool = false;
			_bytes = null;
			_activeStart = 0;
			_availableStart = 0;
		}

		public void Dispose()
		{
		}

		public void ClearAndReturnBuffer()
		{
		}

		public void Commit(int byteCount)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void EnsureAvailableSpace(int byteCount)
		{
		}

		private void EnsureAvailableSpaceCore(int byteCount)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ReturnBufferIfPooled(byte[] buffer)
		{
		}
	}
}
