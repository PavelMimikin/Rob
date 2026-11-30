using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.Entities.Building.RefillAmmo
{
	public class RefillAmmoTargetProvider : TargetProvider
	{
		private readonly RefillAmmoTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public RefillAmmoTargetProvider(RefillAmmoTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
