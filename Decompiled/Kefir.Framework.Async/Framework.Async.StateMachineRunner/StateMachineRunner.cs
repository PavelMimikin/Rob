using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Async.StateMachineRunner;

public class StateMachineRunner<TStateMachine> : IStateMachineRunner, IDisposable where TStateMachine : notnull, IAsyncStateMachine
{
	private static readonly ConcurrentQueue<StateMachineRunner<TStateMachine>> _queue;

	private TStateMachine? _stateMachine;

	public Action MoveNext { get; }

	private StateMachineRunner()
	{
	}

	public static void Create(ref TStateMachine stateMachine, [NotNull] ref IStateMachineRunner? runner)
	{
	}

	private void Run()
	{
	}

	public void Dispose()
	{
	}
}
