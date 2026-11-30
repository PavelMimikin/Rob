using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSelfDamageMessage : Message
	{
		private readonly IPrimitiveData<int> _damage;

		public int Damage
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatSelfDamageMessage(int damage)
		{
		}

		public CheatSelfDamageMessage()
		{
		}
	}
}
