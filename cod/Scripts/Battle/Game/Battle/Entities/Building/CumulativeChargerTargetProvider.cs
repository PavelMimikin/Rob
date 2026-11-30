using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CumulativeCharger;

namespace Game.Battle.Entities.Building
{
	public class CumulativeChargerTargetProvider : TargetProvider
	{
		private readonly CumulativeChargerTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CumulativeChargerModel _model;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly NotificationError _notificationError;

		private readonly List<object> _arguments;

		public CumulativeChargerTargetProvider(CumulativeChargerTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CumulativeChargerModel model, UnavailableTargetActionsKeys unavailableKeys, NotificationError notificationError)
		{
		}

		private bool HasTargetCumulativeInventoryItem()
		{
			return false;
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
