namespace Framework.Core.Queue;

public interface IQueue<T> : IQueueWriter<T>, IQueueReader<T>
{
}
