using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Roulette
{
	public class CheatRouletteSetWinningNumberMessage : Message
	{
		private readonly IPrimitiveData<int> _number;

		public int Number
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

		public CheatRouletteSetWinningNumberMessage(int number)
		{
		}

		public CheatRouletteSetWinningNumberMessage()
		{
		}
	}
}
