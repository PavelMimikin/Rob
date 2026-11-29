using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatReduceIncomeDetentionPointsToOneMessage : Message
{
	private readonly IPrimitiveData<bool> _value;

	public bool Value => false;

	public override string Type => null;

	public CheatReduceIncomeDetentionPointsToOneMessage(bool value)
	{
	}

	public CheatReduceIncomeDetentionPointsToOneMessage()
	{
	}
}
