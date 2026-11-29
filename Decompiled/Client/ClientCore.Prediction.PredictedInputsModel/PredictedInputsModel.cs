using System.Collections.Generic;
using ClientCore.Time;
using Models.Prediction;

namespace ClientCore.Prediction.PredictedInputsModel;

public class PredictedInputsModel : IPredictedInputsModel
{
	private readonly TimeModel _time;

	private readonly Queue<BattleInputData> _inputs;

	public Enumerator<BattleInputData> Inputs
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public PredictedInputsModel(TimeModel time)
	{
	}

	public void AddInput(in BattleInputData inputData)
	{
	}

	public void RemoveOldInputs(long tickIndex)
	{
	}

	void IPredictedInputsModel.AddInput(in BattleInputData inputData)
	{
	}
}
