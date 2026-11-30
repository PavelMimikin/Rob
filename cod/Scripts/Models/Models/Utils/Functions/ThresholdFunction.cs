using System;
using System.Runtime.CompilerServices;

namespace Models.Utils.Functions
{
	public class ThresholdFunction
	{
		[TupleElementNames(new string[] { "thresholdSize", "thresholdValue" })]
		[CompilerGenerated]
		private readonly ValueTuple<int, int>[] _003CThresholds_003Ek__BackingField;

		[TupleElementNames(new string[] { "thresholdSize", "thresholdValue" })]
		public ValueTuple<int, int>[] Thresholds
		{
			[CompilerGenerated]
			get
			{
				return _003CThresholds_003Ek__BackingField;
			}
		}

		public ThresholdFunction([TupleElementNames(new string[] { "thresholdSize", "thresholdValue" })] ValueTuple<int, int>[] thresholds)
		{
		}

		public int CalculateValue(int input)
		{
			return 0;
		}
	}
}
