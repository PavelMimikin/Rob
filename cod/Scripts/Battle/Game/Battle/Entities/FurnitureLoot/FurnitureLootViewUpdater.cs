using Core;
using Core.Updater;
using Game.Battle.EntityModel.FurnitureLoot;
using Game.Global;
using Game.Targets;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootViewUpdater : IUpdater
	{
		private const float _randomAngle = 180f;

		private readonly IUpdater _updater;

		public FurnitureLootViewUpdater(FurnitureLootEntityModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
