using System.Collections.Concurrent;
using Framework.Core.Queue;
using Framework.Network.Command;

namespace Framework.Network.CommandQueue;

public class CommandQueue<T> : ICommandQueue<T>, IQueueWriter<T> where T : notnull, ICommand
{
	private ConcurrentQueue<T>? _commands;

	public void Enqueue(T command)
	{
	}

	public void Execute(long ts)
	{
	}

	public void Open()
	{
	}

	public void Close()
	{
	}

	private static void Dispose(ConcurrentQueue<T> commands)
	{
	}
}
