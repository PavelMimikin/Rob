using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatChangeDetentionPointsMessage : Message
	{
		private readonly IPrimitiveData<int> _diffAmount;

		public int DiffAmount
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

		public CheatChangeDetentionPointsMessage(int amount)
		{
		}

		public CheatChangeDetentionPointsMessage()
		{
		}
	}
}
