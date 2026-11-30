using System;
using System.Buffers;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ReadOnlySequenceStream : Stream
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003CCopyToAsync_003Eg__CoreCopyToAsync_007C16_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public ReadOnlySequenceStream _003C_003E4__this;

			[Nullable(0)]
			public Stream destination;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private Enumerator<byte> _003C_003E7__wrap1;

			private ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Nullable(0)]
		private readonly ReadOnlySequence<byte> source;

		private long position;

		private bool disposed;

		public sealed override bool CanRead
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public sealed override bool CanSeek
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public sealed override bool CanWrite
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public sealed override long Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0L;
			}
		}

		public sealed override long Position
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0L;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
			}
		}

		[NullableContext(0)]
		public ReadOnlySequenceStream(ReadOnlySequence<byte> source)
		{
		}

		[NullableContext(0)]
		public static Stream Create(ReadOnlySequence<byte> sequence)
		{
			return null;
		}

		public sealed override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			return null;
		}

		public sealed override void Flush()
		{
		}

		public sealed override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		public sealed override Task<int> ReadAsync([Nullable(2)] byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		public sealed override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		public sealed override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, [Nullable(2)] AsyncCallback callback, [Nullable(2)] object state)
		{
			return null;
		}

		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public sealed override void SetLength(long value)
		{
		}

		[NullableContext(2)]
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public sealed override int ReadByte()
		{
			return 0;
		}

		[NullableContext(2)]
		public sealed override void Write(byte[] buffer, int offset, int count)
		{
		}

		public sealed override void WriteByte(byte value)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
