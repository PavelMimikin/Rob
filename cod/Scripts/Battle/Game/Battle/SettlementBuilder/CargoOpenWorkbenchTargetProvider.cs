using System;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CargoOpenWorkbench;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchTargetProvider : TargetProvider
	{
		private readonly CargoOpenWorkbenchTargetActions _targetActions;

		private readonly CargoOpenWorkbenchModel _cargoOpenWorkbenchModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly long _publicId;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions;

		private readonly UnityRaycastTargetOptions _options;

		private readonly int _entityId;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		public CargoOpenWorkbenchTargetProvider(CargoOpenWorkbenchTargetActions targetActions, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, IBattleEntitiesModel battleEntitiesModel, ISettlementHelperModel settlementHelperModel, long publicId, UnavailableTargetActionsKeys unavailable, CargoOpenWorkbenchViewDescriptions workbenchViewDescriptions, IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private LocalizedString GetCanOpenBuilderInvalidNotification()
		{
			return null;
		}

		private ValueTuple<LocalizedString, bool> GetPutCargoOnWorkbenchValidation()
		{
			return default(ValueTuple<LocalizedString, bool>);
		}
	}
}
