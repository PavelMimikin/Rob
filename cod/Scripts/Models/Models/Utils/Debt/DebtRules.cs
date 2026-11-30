using Models.References;
using Models.References.Debt;
using Models.References.Location.LocationTraders;

namespace Models.Utils.Debt
{
	public static class DebtRules
	{
		public static bool IsDebtActive(TutorialStepDescription tutorialStep, bool isDebtPaid, DebtConfig config)
		{
			return false;
		}

		public static bool IsDebtCollector(LocationNpcDescription npc)
		{
			return false;
		}

		public static bool CanPay(int coins, DebtConfig config)
		{
			return false;
		}

		public static bool HasImprisonmentYearsBonus(bool isDebtPaid, bool isBonusUsed)
		{
			return false;
		}
	}
}
