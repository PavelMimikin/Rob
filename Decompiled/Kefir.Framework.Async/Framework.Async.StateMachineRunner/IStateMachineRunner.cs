using System;

namespace Framework.Async.StateMachineRunner;

public interface IStateMachineRunner : IDisposable
{
	Action MoveNext { get; }
}
