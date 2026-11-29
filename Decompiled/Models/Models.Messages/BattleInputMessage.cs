using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Prediction;

namespace Models.Messages;

public class BattleInputMessage : Message
{
	private readonly IPrimitiveData<long> _worldStateIndex;

	private readonly BattleInputMessageData _previousInput;

	private readonly BattleInputMessageData _currentInput;

	public override string Type => null;

	public long WorldStateIndex => 0L;

	public BattleInputData PreviousInput => default;

	public BattleInputData CurrentInput => default;

	public void Set(long worldStateIndex, in BattleInputData previousInput, in BattleInputData currentInput)
	{
	}
}
