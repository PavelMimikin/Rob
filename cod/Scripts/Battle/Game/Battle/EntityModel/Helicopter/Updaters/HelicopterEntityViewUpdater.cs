using Core;
using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Targets;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.References;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public HelicopterEntityViewUpdater(HelicopterEntityModel entityModel, HelicopterEntityView view, HelicopterViewDescriptions helicopterViewDescriptions, HelicopterSkinViewDescription helicopterSkinViewDescription, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable, GlobalModel globalModel, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, BattleModeDescription battleMode, LightProbesManager lightProbesManager)
		{
		}

		public void Update()
		{
		}
	}
}
