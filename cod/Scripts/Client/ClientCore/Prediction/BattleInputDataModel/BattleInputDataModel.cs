using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace ClientCore.Prediction.BattleInputDataModel
{
	public class BattleInputDataModel : IBattleInputDataModel
	{
		public bool HasNewInputData { get; private set; }

		public BattleInputData InputData { get; private set; }

		public void SetNew([In][IsReadOnly] ref BattleInputData inputData)
		{
		}

		public void Clear()
		{
		}

		void IBattleInputDataModel.SetNew([In][IsReadOnly] ref BattleInputData inputData)
		{
		}
	}
}
