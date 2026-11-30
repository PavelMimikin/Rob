using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.MoneyWorkbench
{
	[BinarySerializable]
	public class MoneyWorkbenchBonusConfig
	{
		[CompilerGenerated]
		private readonly MoneyWorkbenchBonusEntry[] _003CBonusPerAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBrokenCablePenaltyPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRepairBrokenCableDuration_003Ek__BackingField;

		public MoneyWorkbenchBonusEntry[] BonusPerAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonusPerAmount_003Ek__BackingField;
			}
		}

		public int BrokenCablePenaltyPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CBrokenCablePenaltyPercent_003Ek__BackingField;
			}
		}

		public long RepairBrokenCableDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairBrokenCableDuration_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchBonusConfig(MoneyWorkbenchBonusEntry[] bonusPerAmount, int brokenCablePenaltyPercent, long repairBrokenCableDuration)
		{
		}
	}
}
