using System.Collections.Generic;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.WorldEntities;

namespace Models.Systems
{
	public class PhysicsDebugCollectClientNotPredictedEntitiesSystem : System<int>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly List<CarModel> _notPredictedCars;

		private readonly List<HelicopterModel> _notPredictedHelicopters;

		private readonly List<BattleCharacterModel> _notPredictedBattleCharacters;

		private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly HashSet<int> _predictedEntities;

		public PhysicsDebugCollectClientNotPredictedEntitiesSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers, WorldEntitiesModel worldEntitiesModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
