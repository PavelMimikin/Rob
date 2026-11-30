using System.Runtime.CompilerServices;

namespace Models.Utils.Functions
{
	public class StepBasedFunction
	{
		[CompilerGenerated]
		private readonly int _003CStepSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CValuePerStep_003Ek__BackingField;

		public int StepSize
		{
			[CompilerGenerated]
			get
			{
				return _003CStepSize_003Ek__BackingField;
			}
		}

		public int ValuePerStep
		{
			[CompilerGenerated]
			get
			{
				return _003CValuePerStep_003Ek__BackingField;
			}
		}

		public StepBasedFunction(int stepSize, int valuePerStep)
		{
		}

		public int CalculateValue(int input)
		{
			return 0;
		}
	}
}
