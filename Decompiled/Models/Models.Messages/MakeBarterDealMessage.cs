using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class MakeBarterDealMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<int> _recipeIndex;

	public int TraderEntityId => 0;

	public int RecipeIndex => 0;

	public override string Type => null;

	public MakeBarterDealMessage(int entityId, int recipeIndex)
	{
	}

	public MakeBarterDealMessage()
	{
	}
}
