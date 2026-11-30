using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Prediction;

namespace Models.Models.Inputs
{
	public class InputsModel : IEnumerable<BattleInputData>, IEnumerable
	{
		private readonly Dictionary<long, BattleInputData> _inputs;

		public void Add(long tickIndex, long inputTickIndex, [In][IsReadOnly] ref BattleInputData inputData)
		{
		}

		public bool TryGetInput(long tickIndex, out BattleInputData inputData)
		{
			inputData = default(BattleInputData);
			return false;
		}

		public void Remove(long tickIndex)
		{
		}

		public IEnumerator<BattleInputData> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
