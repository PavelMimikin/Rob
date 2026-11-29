using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle;

public class UserChangeObjectStartOffsetIndexMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType;

	private readonly IPrimitiveData<int> _startOffsetIndex;

	public ClanConquestObjectTypeDescription ObjectType => null;

	public int StartOffsetIndex => 0;

	public override string Type => null;

	public UserChangeObjectStartOffsetIndexMessage(ClanConquestObjectTypeDescription objectType, int startOffsetIndex)
	{
	}

	public UserChangeObjectStartOffsetIndexMessage()
	{
	}
}
