using System;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Async.StateMachineRunner;

namespace Framework.Async.AsyncBuilder
{
	[NullableContext(1)]
	[Nullable(0)]
	public class AsyncBuilder<T> : IAsyncBuilder<IAwaiter<T>, T>
	{
		[Nullable(2)]
		private IStateMachineRunner _runner;

		private readonly Awaiter<T> _awaiter;

		public IAwaiter<T> Task
		{
			get
			{
				return null;
			}
		}

		public static AsyncBuilder<T> Create()
		{
			return null;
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

		public void SetResult(T result)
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
