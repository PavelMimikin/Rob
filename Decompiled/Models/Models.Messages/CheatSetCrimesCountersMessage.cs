using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSetCrimesCountersMessage : Message
{
	private readonly IPrimitiveData<int> _killsCount;

	private readonly IPrimitiveData<int> _exchangedCargoCount;

	public int KillsCount => 0;

	public int ExchangedCargoCount => 0;

	public override string Type => null;

	public CheatSetCrimesCountersMessage(int killsCount, int exchangedCargoCount)
	{
	}

	public CheatSetCrimesCountersMessage()
	{
	}
}
