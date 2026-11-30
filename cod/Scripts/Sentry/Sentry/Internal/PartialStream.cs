using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class PartialStream : Stream
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadAsync_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

			[Nullable(0)]
			public PartialStream _003C_003E4__this;

			public int count;

			[Nullable(0)]
			public byte[] buffer;

			public int offset;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private ConfiguredValueTaskAwaiter<int> _003C_003Eu__1;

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

		private readonly Stream _innerStream;

		private readonly long _offset;

		private readonly long? _length;

		private long _position;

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

		public PartialStream(Stream innerStream, long offset, long? length)
		{
		}

		[AsyncStateMachine(typeof(_003CReadAsync_003Ed__16))]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		[ExcludeFromCodeCoverage]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		[ExcludeFromCodeCoverage]
		public override void SetLength(long value)
		{
		}

		[ExcludeFromCodeCoverage]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		[ExcludeFromCodeCoverage]
		public override void Flush()
		{
		}
	}
}
