using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ZstdNet
{
	public class DecompressionStream : Stream
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadInternalAsync_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

			public DecompressionStream _003C_003E4__this;

			public Memory<byte> buffer;

			public CancellationToken cancellationToken;

			private ExternMethods.ZSTD_Buffer _003Cinput_003E5__2;

			private ExternMethods.ZSTD_Buffer _003Coutput_003E5__3;

			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Stream innerStream;

		private readonly byte[] inputBuffer;

		private readonly int bufferSize;

		private IntPtr dStream;

		private UIntPtr pos;

		private UIntPtr size;

		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public DecompressionStream(Stream stream)
		{
		}

		public DecompressionStream(Stream stream, int bufferSize)
		{
		}

		public DecompressionStream(Stream stream, DecompressionOptions options, int bufferSize = 0)
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		private int ReadInternal(Span<byte> buffer)
		{
			return 0;
		}

		[AsyncStateMachine(typeof(_003CReadInternalAsync_003Ed__12))]
		private Task<int> ReadInternalAsync(Memory<byte> buffer, CancellationToken cancellationToken)
		{
			return null;
		}

		private void Decompress(Span<byte> buffer, ref ExternMethods.ZSTD_Buffer output, ref ExternMethods.ZSTD_Buffer input)
		{
		}

		private int FillInputBuffer(Span<byte> inputSpan, ref ExternMethods.ZSTD_Buffer input)
		{
			return 0;
		}

		~DecompressionStream()
		{
		}

		public override void Flush()
		{
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private void EnsureParamsValid(byte[] buffer, int offset, int count)
		{
		}

		private void EnsureNotDisposed()
		{
		}
	}
}
