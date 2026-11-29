using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class CheatJoinBattleRoomAsObserverMessage : Message
{
	private readonly IPrimitiveData<BattleModeDescription> _battleMode;

	private readonly IPrimitiveData<string> _roomId;

	public BattleModeDescription BattleMode => null;

	public string RoomId => null;

	public override string Type => null;

	public CheatJoinBattleRoomAsObserverMessage(BattleModeDescription battleMode, string roomId)
	{
	}

	public CheatJoinBattleRoomAsObserverMessage()
	{
	}
}
