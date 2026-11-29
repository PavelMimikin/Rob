using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Builder;

public class SwapBuilderMessage : Message
{
	private readonly IPrimitiveData<int> _firstSlotEntityId;

	private readonly IPrimitiveData<int> _secondSlotEntityId;

	public int FirstSlotEntityId => 0;

	public int SecondSlotEntityId => 0;

	public override string Type => null;

	public SwapBuilderMessage(int firstSlotEntityId, int secondSlotEntityId)
	{
	}

	public SwapBuilderMessage()
	{
	}
}
