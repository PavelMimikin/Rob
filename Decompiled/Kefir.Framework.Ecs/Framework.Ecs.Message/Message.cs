using Framework.Replication.Data;

namespace Framework.Ecs.Message;

public abstract class Message : CompositeData, IMessage, IData
{
	public const int MaxTypeLength = 64;

	public abstract string Type { get; }
}
