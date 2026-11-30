using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Framework.Core.Queue;
using Framework.Network.Command;

namespace Framework.Network.CommandQueue
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class CommandQueue<T> : ICommandQueue<T>, IQueueWriter<T> where T : ICommand
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private ConcurrentQueue<T> _commands;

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
}
