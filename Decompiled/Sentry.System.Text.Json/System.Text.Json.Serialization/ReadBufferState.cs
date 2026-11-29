using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json.Serialization;

[StructLayout(LayoutKind.Auto)]
internal struct ReadBufferState(int initialBufferSize) : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReadFromStreamAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<ReadBufferState> _003C_003Et__builder;

		public ReadBufferState _003C_003E4__this;

		public bool fillBuffer;

		public Stream utf8Json;

		public CancellationToken cancellationToken;

		private ReadBufferState _003CbufferState_003E5__2;

		private int _003CminBufferCount_003E5__3;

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

	private byte[] _buffer = null;

	private byte _offset = 0;

	private int _count = 0;

	private int _maxCount = 0;

	private bool _isFirstBlock = false;

	private bool _isFinalBlock = false;

	private const int UnsuccessfulReadCountThreshold = 5;

	private int _unsuccessfulReadCount = 0;

	public bool IsFinalBlock => false;

	public ReadOnlySpan<byte> Bytes => default;

	[AsyncStateMachine(typeof(_003CReadFromStreamAsync_003Ed__13))]
	public readonly ValueTask<ReadBufferState> ReadFromStreamAsync(Stream utf8Json, CancellationToken cancellationToken, bool fillBuffer = true)
	{
		return default;
	}

	public void ReadFromStream(Stream utf8Json)
	{
	}

	public void AdvanceBuffer(int bytesConsumed)
	{
	}

	private void ProcessReadBytes()
	{
	}

	public void Dispose()
	{
	}
}
