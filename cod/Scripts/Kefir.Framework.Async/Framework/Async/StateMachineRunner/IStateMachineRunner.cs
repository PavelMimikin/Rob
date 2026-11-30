using System;
using System.Runtime.CompilerServices;

namespace Framework.Async.StateMachineRunner
{
	[NullableContext(1)]
	public interface IStateMachineRunner : IDisposable
	{
		Action MoveNext { get; }
	}
}
