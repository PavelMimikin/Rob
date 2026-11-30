using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.PointOfInterest;
using Models.References.Battle;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestTargetProvider : TargetActionsProvider
	{
		private readonly PointOfInterestTargetActions _actions;

		private readonly PointOfInterestModel _model;

		private readonly BattleModel _battleModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly INow _now;

		public PointOfInterestTargetProvider(PointOfInterestTargetActions actions, PointOfInterestModel model, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys, INow now)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private bool TryGetRoleInvalidNotification(PlayerRoleDescription role, out LocalizedString notification, out LocalizedString description)
		{
			notification = null;
			description = null;
			return false;
		}
	}
}
