using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Debt;

[BinarySerializable]
public class DebtConfig
{
	public int CoinsAmount { get; }

	public IReadOnlyList<DebtRewardItemDescription> Rewards { get; }

	public int ImprisonmentYearsBonus { get; }

	public Func<TutorialStepDescription> UnlockTutorialStepFunc { get; }

	public TutorialStepDescription UnlockTutorialStep => null;

	public DebtConfig(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc)
	{
	}
}
