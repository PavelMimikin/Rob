using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSelfDamageMessage : Message
{
	private readonly IPrimitiveData<int> _damage;

	public int Damage => 0;

	public override string Type => null;

	public CheatSelfDamageMessage(int damage)
	{
	}

	public CheatSelfDamageMessage()
	{
	}
}
