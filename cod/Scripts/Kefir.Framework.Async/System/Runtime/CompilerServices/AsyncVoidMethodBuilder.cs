using Framework.Async.StateMachineRunner;

namespace System.Runtime.CompilerServices
{
	[NullableContext(1)]
	[Nullable(0)]
	public struct AsyncVoidMethodBuilder
	{
		[Nullable(2)]
		private IStateMachineRunner _runner;

		public static AsyncVoidMethodBuilder Create()
		{
			return default(AsyncVoidMethodBuilder);
		}

		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
		}

		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		public void SetException(Exception exception)
		{
		}

		public void SetResult()
		{
		}

		private void Clear()
		{
		}

		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}

		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}
	}
}
