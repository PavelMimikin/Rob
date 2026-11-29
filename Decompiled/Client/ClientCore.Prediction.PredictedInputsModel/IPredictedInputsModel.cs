using System.Collections.Generic;
using Models.Prediction;

namespace ClientCore.Prediction.PredictedInputsModel;

public interface IPredictedInputsModel
{
	Enumerator<BattleInputData> Inputs { get; }

	void AddInput(in BattleInputData inputData);

	void RemoveOldInputs(long tickIndex);
}
