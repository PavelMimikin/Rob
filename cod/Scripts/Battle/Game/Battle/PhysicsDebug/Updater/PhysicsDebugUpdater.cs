using ClientCore.Models.CheatModel;
using ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.PhysicsDebug.View;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Network.Connection;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly ICheatModel _cheatModel;

		public PhysicsDebugUpdater(PhysicsDebugView view, IRoomConnection roomConnection, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions, CharacterSexesViewDescription characterSexesViewDescription, TimeModel time, IBattleEntitiesModel battleEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, ICheatModel cheatModel)
		{
		}

		public void Update()
		{
		}
	}
}
