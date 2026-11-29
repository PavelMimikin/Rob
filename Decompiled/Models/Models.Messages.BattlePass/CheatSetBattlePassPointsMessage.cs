using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.BattlePass;

public class CheatSetBattlePassPointsMessage : Message
{
	private readonly IPrimitiveData<int> _amount;

	public int Points => 0;

	public override string Type => null;

	public CheatSetBattlePassPointsMessage(int amount)
	{
	}

	public CheatSetBattlePassPointsMessage()
	{
	}
}
