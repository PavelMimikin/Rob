using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace ClientCore.Prediction.BattleInputDataModel
{
	public interface IBattleInputDataModel
	{
		bool HasNewInputData { get; }

		BattleInputData InputData { get; }

		void SetNew([In][IsReadOnly] ref BattleInputData inputData);

		void Clear();
	}
}
