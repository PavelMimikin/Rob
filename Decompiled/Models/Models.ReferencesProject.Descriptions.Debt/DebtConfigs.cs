using System;
using System.Collections.Generic;
using Models.References;
using Models.References.Debt;

namespace Models.ReferencesProject.Descriptions.Debt;

public static class DebtConfigs
{
	public static DebtConfig Default { get; }

	private static DebtConfig New(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc)
	{
		return null;
	}

	private static DebtRewardItemDescription Item<TItem>(TItem item)
	{
		return null;
	}
}
