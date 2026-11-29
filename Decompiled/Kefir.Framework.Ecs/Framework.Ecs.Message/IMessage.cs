using Framework.Replication.Data;

namespace Framework.Ecs.Message;

public interface IMessage : IData
{
	string Type { get; }
}
