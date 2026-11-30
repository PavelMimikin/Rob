using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CargoChargeWorkbench;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.PublicId;
using Models.Models.SettlementBonus;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchTargetProvider : TargetProvider
	{
		private readonly CargoChargeWorkbenchTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoChargeWorkbenchModel _model;

		private readonly long _publicId;

		private readonly int _entityId;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly SettlementBonusModel _settlementBonusModel;

		public CargoChargeWorkbenchTargetProvider(CargoChargeWorkbenchModel model, CargoChargeWorkbenchTargetActions targetActions, BattleModel battleModel, PublicIdModel publicId, UnavailableTargetActionsKeys unavailable)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private LocalizedString GetCanOpenInventoryInvalidNotification(PlayerEntityModel player)
		{
			return null;
		}

		private LocalizedString GetCanHarvestInvalidNotification(PlayerEntityModel player)
		{
			return null;
		}

		private LocalizedString GetCanOpenBuilderInvalidNotification(PlayerEntityModel player)
		{
			return null;
		}

		private void UpdatePutCargoAction()
		{
		}
	}
}
