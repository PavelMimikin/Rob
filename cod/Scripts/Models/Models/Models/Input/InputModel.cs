using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace Models.Models.Input
{
	public class InputModel
	{
		private BattleInputData _inputData;

		private bool _hasInput;

		public void SetInput([In][IsReadOnly] ref BattleInputData inputData)
		{
		}

		public bool TryGetInput(out BattleInputData inputData)
		{
			inputData = default(BattleInputData);
			return false;
		}

		public void Clear()
		{
		}
	}
}
