using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal.Extensions;

internal static class StreamExtensions
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReadByteChunkAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public int expectedLength;

		public Stream stream;

		public CancellationToken cancellationToken;

		private PooledBuffer<byte> _003Cbuffer_003E5__2;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReadLineAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private PooledBuffer<byte> _003Cbuffer_003E5__2;

		private MemoryStream _003Cresult_003E5__3;

		private int _003Coverreach_003E5__4;

		private bool _003Cfound_003E5__5;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSkipNewlinesAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private PooledBuffer<byte> _003Cbuffer_003E5__2;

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

	private static readonly byte[] NewlineBuffer;

	[AsyncStateMachine(typeof(_003CReadLineAsync_003Ed__0))]
	public static Task<byte[]> ReadLineAsync(this Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSkipNewlinesAsync_003Ed__1))]
	public static Task SkipNewlinesAsync(this Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadByteChunkAsync_003Ed__2))]
	public static Task<byte[]> ReadByteChunkAsync(this Stream stream, int expectedLength, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static Task WriteNewlineAsync(this Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static void WriteNewline(this Stream stream)
	{
	}

	public static long? TryGetLength(this Stream stream)
	{
		return null;
	}

	public static bool IsFileStream(this Stream? stream)
	{
		return false;
	}
}
