using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Debt;

namespace Models.ReferencesProject.Descriptions.Debt
{
	public static class DebtConfigs
	{
		[CompilerGenerated]
		private static readonly DebtConfig _003CDefault_003Ek__BackingField;

		public static DebtConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static DebtConfig New(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc)
		{
			return null;
		}

		private static DebtRewardItemDescription Item<TItem>(TItem item)
		{
			return null;
		}
	}
}
