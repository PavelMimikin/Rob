using Models.Prediction;

namespace ClientCore.Prediction.BattleInputCache;

public class BattleInputCache : IBattleInputCache
{
	private BattleInputData _previousInput;

	private BattleInputData _currentInput;

	public BattleInputData PreviousInput => default;

	public BattleInputData CurrentInput => default;

	public void SetNewInput(in BattleInputData inputData)
	{
	}

	void IBattleInputCache.SetNewInput(in BattleInputData inputData)
	{
	}
}
