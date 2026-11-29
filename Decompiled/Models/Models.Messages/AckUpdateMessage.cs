using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class AckUpdateMessage : Message
{
	private readonly IPrimitiveData<long> _worldStateIndex;

	public override string Type => null;

	public long WorldStateIndex => 0L;

	public void SetIndex(long index)
	{
	}
}
