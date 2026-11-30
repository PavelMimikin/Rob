using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Debt
{
	[BinarySerializable]
	public class DebtConfig
	{
		[CompilerGenerated]
		private readonly int _003CCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DebtRewardItemDescription> _003CRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TutorialStepDescription> _003CUnlockTutorialStepFunc_003Ek__BackingField;

		public int CoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAmount_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DebtRewardItemDescription> Rewards
		{
			[CompilerGenerated]
			get
			{
				return _003CRewards_003Ek__BackingField;
			}
		}

		public int ImprisonmentYearsBonus
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsBonus_003Ek__BackingField;
			}
		}

		public Func<TutorialStepDescription> UnlockTutorialStepFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockTutorialStepFunc_003Ek__BackingField;
			}
		}

		public TutorialStepDescription UnlockTutorialStep
		{
			get
			{
				return null;
			}
		}

		public DebtConfig(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc)
		{
		}
	}
}
