using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace ClientCore.Prediction.BattleInputCache
{
	public class BattleInputCache : IBattleInputCache
	{
		private BattleInputData _previousInput;

		private BattleInputData _currentInput;

		public BattleInputData PreviousInput
		{
			get
			{
				return default(BattleInputData);
			}
		}

		public BattleInputData CurrentInput
		{
			get
			{
				return default(BattleInputData);
			}
		}

		public void SetNewInput([In][IsReadOnly] ref BattleInputData inputData)
		{
		}

		void IBattleInputCache.SetNewInput([In][IsReadOnly] ref BattleInputData inputData)
		{
		}
	}
}
