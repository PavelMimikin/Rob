using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Bribe
{
	[BinarySerializable]
	public class BribeConfig
	{
		[CompilerGenerated]
		private readonly int _003CStepCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanSpendRemainder_003Ek__BackingField;

		public int StepCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CStepCoinsAmount_003Ek__BackingField;
			}
		}

		public int MaxCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCoinsAmount_003Ek__BackingField;
			}
		}

		public bool CanSpendRemainder
		{
			[CompilerGenerated]
			get
			{
				return _003CCanSpendRemainder_003Ek__BackingField;
			}
		}

		public BribeConfig(int stepCoinsAmount, int maxCoinsAmount, bool canSpendRemainder)
		{
		}
	}
}
