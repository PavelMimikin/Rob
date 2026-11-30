using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Async.StateMachineRunner
{
	[NullableContext(1)]
	[Nullable(0)]
	public class StateMachineRunner<TStateMachine> : IStateMachineRunner, IDisposable where TStateMachine : IAsyncStateMachine
	{
		private static readonly ConcurrentQueue<StateMachineRunner<TStateMachine>> _queue;

		[Nullable(2)]
		private TStateMachine _stateMachine;

		[CompilerGenerated]
		private readonly Action _003CMoveNext_003Ek__BackingField;

		public Action MoveNext
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveNext_003Ek__BackingField;
			}
		}

		private StateMachineRunner()
		{
		}

		public static void Create(ref TStateMachine stateMachine, [Nullable(2)][NotNull] ref IStateMachineRunner runner)
		{
		}

		private void Run()
		{
		}

		public void Dispose()
		{
		}
	}
}
