using Models.Prediction;

namespace ClientCore.Prediction.BattleInputDataModel;

public interface IBattleInputDataModel
{
	bool HasNewInputData { get; }

	BattleInputData InputData { get; }

	void SetNew(in BattleInputData inputData);

	void Clear();
}
