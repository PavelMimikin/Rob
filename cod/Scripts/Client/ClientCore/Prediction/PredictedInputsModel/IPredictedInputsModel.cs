using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace ClientCore.Prediction.PredictedInputsModel
{
	public interface IPredictedInputsModel
	{
		Enumerator<BattleInputData> Inputs { get; }

		void AddInput([In][IsReadOnly] ref BattleInputData inputData);

		void RemoveOldInputs(long tickIndex);
	}
}
