using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Vip
{
	[BinarySerializable]
	public class VipConfig
	{
		[CompilerGenerated]
		private readonly int _003CLaunderingSpeedBonusPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCopRewardBonusPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPrisonConversionValueBonusPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMoneyStashExtraLinesCount_003Ek__BackingField;

		public int LaunderingSpeedBonusPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingSpeedBonusPercent_003Ek__BackingField;
			}
		}

		public int CopRewardBonusPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRewardBonusPercent_003Ek__BackingField;
			}
		}

		public int PrisonConversionValueBonusPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonConversionValueBonusPercent_003Ek__BackingField;
			}
		}

		public int MoneyStashExtraLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyStashExtraLinesCount_003Ek__BackingField;
			}
		}

		public VipConfig(int launderingSpeedBonusPercent, int copRewardBonusPercent, int prisonConversionValueBonusPercent, int moneyStashExtraLinesCount)
		{
		}
	}
}
