using System;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchTargetProvider : TargetProvider
	{
		private readonly CargoExchangeWorkbenchTargetActions _targetActions;

		private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly long _publicId;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly UnityRaycastTargetOptions _options;

		private readonly int _entityId;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		public CargoExchangeWorkbenchTargetProvider(CargoExchangeWorkbenchTargetActions targetActions, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, IBattleEntitiesModel battleEntitiesModel, ISettlementHelperModel settlementHelperModel, long publicId, UnavailableTargetActionsKeys unavailable, IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private ValueTuple<LocalizedString, bool> GetCanOpenBuilderInvalidNotification()
		{
			return default(ValueTuple<LocalizedString, bool>);
		}

		private ValueTuple<LocalizedString, bool> GetPutCargoOnWorkbenchValidation()
		{
			return default(ValueTuple<LocalizedString, bool>);
		}
	}
}
