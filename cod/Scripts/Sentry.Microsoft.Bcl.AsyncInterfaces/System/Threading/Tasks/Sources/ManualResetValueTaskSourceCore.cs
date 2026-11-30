using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks.Sources
{
	[StructLayout(LayoutKind.Auto)]
	[NullableContext(1)]
	[Nullable(0)]
	internal struct ManualResetValueTaskSourceCore<TResult>
	{
		private Action<object> _continuation;

		private object _continuationState;

		private ExecutionContext _executionContext;

		private object _capturedContext;

		private bool _completed;

		private TResult _result;

		private ExceptionDispatchInfo _error;

		private short _version;

		public bool RunContinuationsAsynchronously
		{
			[IsReadOnly]
			get;
			set; }

		public short Version
		{
			get
			{
				return 0;
			}
		}

		public void Reset()
		{
		}

		public void SetResult(TResult result)
		{
		}

		public void SetException(Exception error)
		{
		}

		public ValueTaskSourceStatus GetStatus(short token)
		{
			return (ValueTaskSourceStatus)0;
		}

		public TResult GetResult(short token)
		{
			return default(TResult);
		}

		[NullableContext(2)]
		public void OnCompleted([Nullable(new byte[] { 1, 2 })] Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
		}

		private void ValidateToken(short token)
		{
		}

		private void SignalCompletion()
		{
		}

		private void InvokeContinuation()
		{
		}
	}
}
