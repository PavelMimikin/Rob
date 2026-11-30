using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.LocationEvents;
using Models.References.Battle;
using Models.References.CashWithdrawal;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public static class CashWithdrawalRules
	{
		public enum ValidationResult
		{
			Available = 0,
			UnavailableByRole = 1,
			Disabled = 2,
			TraderIsBusy = 3,
			NotEnoughMoney = 4,
			NotEnoughSpace = 5,
			HasNotBankAccount = 6,
			UnavailableByKnocked = 7,
			DeadNpc = 8
		}

		public static ValidationResult ValidateWithdrawalCashAction(PlayerEntityModel player, LocationEventModel locationEventModel, LocationCashWithdrawalDescription locationCashWithdrawalDescription, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
			return ValidationResult.Available;
		}

		private static bool IsValidByContainer(INow now, LocationEventModel locationEventModel, LocationCashWithdrawalDescription locationCashWithdrawalDescription, IBattleEntitiesModel battleEntitiesModel, PlayerRoleDescription targetRole)
		{
			return false;
		}
	}
}
