using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ZstdNet
{
	public class CompressionStream : Stream
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFlushCompressStreamAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CompressionStream _003C_003E4__this;

			public CancellationToken cancellationToken;

			public ExternMethods.ZSTD_EndDirective directive;

			private ExternMethods.ZSTD_Buffer _003Cinput_003E5__2;

			private ExternMethods.ZSTD_Buffer _003Coutput_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWriteInternalAsync_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ReadOnlyMemory<byte> buffer;

			public CompressionStream _003C_003E4__this;

			public CancellationToken cancellationToken;

			private ExternMethods.ZSTD_Buffer _003Cinput_003E5__2;

			private ExternMethods.ZSTD_Buffer _003Coutput_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly byte[] outputBuffer;

		private readonly int bufferSize;

		private IntPtr cStream;

		private UIntPtr pos;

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

		public CompressionStream(Stream stream)
		{
		}

		public CompressionStream(Stream stream, int bufferSize)
		{
		}

		public CompressionStream(Stream stream, CompressionOptions options, int bufferSize = 0)
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		private void WriteInternal(ReadOnlySpan<byte> buffer)
		{
		}

		[AsyncStateMachine(typeof(_003CWriteInternalAsync_003Ed__11))]
		private Task WriteInternalAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken)
		{
			return null;
		}

		private UIntPtr Compress(ReadOnlySpan<byte> buffer, ref ExternMethods.ZSTD_Buffer output, ref ExternMethods.ZSTD_Buffer input, ExternMethods.ZSTD_EndDirective directive)
		{
			return (UIntPtr)0u;
		}

		private void FlushOutputBuffer(ReadOnlySpan<byte> outputSpan)
		{
		}

		private Task FlushOutputBufferAsync(ref ExternMethods.ZSTD_Buffer output, CancellationToken cancellationToken)
		{
			return null;
		}

		~CompressionStream()
		{
		}

		public override void Flush()
		{
		}

		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		private void FlushCompressStream(ExternMethods.ZSTD_EndDirective directive)
		{
		}

		[AsyncStateMachine(typeof(_003CFlushCompressStreamAsync_003Ed__30))]
		private Task FlushCompressStreamAsync(ExternMethods.ZSTD_EndDirective directive, CancellationToken cancellationToken)
		{
			return null;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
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
