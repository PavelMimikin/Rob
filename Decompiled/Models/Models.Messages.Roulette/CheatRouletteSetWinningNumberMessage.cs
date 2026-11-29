using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Roulette;

public class CheatRouletteSetWinningNumberMessage : Message
{
	private readonly IPrimitiveData<int> _number;

	public int Number => 0;

	public override string Type => null;

	public CheatRouletteSetWinningNumberMessage(int number)
	{
	}

	public CheatRouletteSetWinningNumberMessage()
	{
	}
}
