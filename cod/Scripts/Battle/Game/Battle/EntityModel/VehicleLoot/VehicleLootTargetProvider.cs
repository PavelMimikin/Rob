using Game.Battle.Entities.VehicleLoot;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.EntityModel.VehicleLoot
{
	public class VehicleLootTargetProvider : TargetProvider
	{
		private readonly VehicleLootTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public VehicleLootTargetProvider(VehicleLootTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
