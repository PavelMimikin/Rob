using ClientCore.DataTickModel;
using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Unity.Profiling;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerEntityModelUpdater : IUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly IUpdater _updater;

		private readonly IUpdater _idleUpdater;

		private readonly IUpdater _inVehicleUpdater;

		private readonly IUpdater _arrestingUpdater;

		private readonly IUpdater _deathUpdater;

		private readonly IUpdater _knockedOutUpdater;

		private readonly IUpdater _knockedDownUpdater;

		private readonly IUpdater _inPredictedVehicleUpdater;

		private readonly IUpdater _inventoryUpdater;

		private readonly IUpdater _hiddenUpdater;

		private readonly IUpdater _beforeStatesUpdater;

		private readonly ProfilerMarker _marker;

		public PlayerEntityModelUpdater(BattleModel battleModel, PlayerEntityModel entityModel, GlobalModel globalModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, IBattleEntityDataModels battleEntityDataModels, IDataTickModel dataTickModel, BattleScreenContent content, SensitivityModel sensitivityModel, float armorVisibleTime, BattleScreenView battleScreenView, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, DisconnectInfoModel disconnectInfoModel)
		{
		}

		public void Update()
		{
		}
	}
}
