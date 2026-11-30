using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.FurnitureLoot;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootTargetProvider : TargetProvider
	{
		private readonly FurnitureLootTargetActions _targetActions;

		private readonly FurnitureLootEntityModel _lootEntityModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public FurnitureLootTargetProvider(FurnitureLootTargetActions targetActions, FurnitureLootEntityModel lootEntityModel, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
