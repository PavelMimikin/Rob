using ClientCore.DataTickModel;
using ClientCore.Prediction;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterEntityModelUpdater : IUpdater
	{
		private readonly BattleCharacterModel _server;

		private readonly IUpdater _idleUpdater;

		private readonly IUpdater _updater;

		public BattleCharacterEntityModelUpdater(BattleCharacterEntityModel entityModel, BattleModel battleModel, IDataTickModel dataTickModel, TimeModel time, RaycastModel raycastModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent content, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, PredictionSimulationModel predictionSimulationModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
