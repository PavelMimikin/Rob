using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.LocationEvents;
using Models.References.Battle;
using Models.References.CashWithdrawal;

namespace Game.Battle.EntityModel.CashWithdrawal;

public static class CashWithdrawalRules
{
	public enum ValidationResult
	{
		Available,
		UnavailableByRole,
		Disabled,
		TraderIsBusy,
		NotEnoughMoney,
		NotEnoughSpace,
		HasNotBankAccount,
		UnavailableByKnocked,
		DeadNpc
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
