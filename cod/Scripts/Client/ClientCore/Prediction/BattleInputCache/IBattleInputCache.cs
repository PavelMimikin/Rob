using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace ClientCore.Prediction.BattleInputCache
{
	public interface IBattleInputCache
	{
		BattleInputData PreviousInput { get; }

		BattleInputData CurrentInput { get; }

		void SetNewInput([In][IsReadOnly] ref BattleInputData inputData);
	}
}
