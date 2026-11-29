using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSetImprisonmentYearsMessage : Message
{
	private readonly IPrimitiveData<int> _amount;

	public int Years => 0;

	public override string Type => null;

	public CheatSetImprisonmentYearsMessage(int amount)
	{
	}

	public CheatSetImprisonmentYearsMessage()
	{
	}
}
