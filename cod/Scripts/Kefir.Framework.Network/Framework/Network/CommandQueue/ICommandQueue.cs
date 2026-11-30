using Framework.Core.Queue;
using Framework.Network.Command;

namespace Framework.Network.CommandQueue
{
	public interface ICommandQueue<in T> : IQueueWriter<T> where T : ICommand
	{
		void Execute(long ts);

		void Open();

		void Close();
	}
}
