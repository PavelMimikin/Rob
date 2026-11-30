using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Targets;
using Models.Models.PrimitiveModel;

namespace Game.Battle.Target
{
	public class LootContainerTargetProvider : TargetActionsProvider
	{
		private readonly LootContainerTargetActions _targetActions;

		private readonly IPrimitiveModel<bool> _hasCargo;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public LootContainerTargetProvider(LootContainerTargetActions targetActions, IPrimitiveModel<bool> hasCargo, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
