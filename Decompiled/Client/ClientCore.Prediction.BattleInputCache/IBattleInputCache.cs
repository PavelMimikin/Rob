using Models.Prediction;

namespace ClientCore.Prediction.BattleInputCache;

public interface IBattleInputCache
{
	BattleInputData PreviousInput { get; }

	BattleInputData CurrentInput { get; }

	void SetNewInput(in BattleInputData inputData);
}
