using Models.Prediction;

namespace ClientCore.Prediction.BattleInputDataModel;

public class BattleInputDataModel : IBattleInputDataModel
{
	public bool HasNewInputData { get; private set; }

	public BattleInputData InputData { get; private set; }

	public void SetNew(in BattleInputData inputData)
	{
	}

	public void Clear()
	{
	}

	void IBattleInputDataModel.SetNew(in BattleInputData inputData)
	{
	}
}
