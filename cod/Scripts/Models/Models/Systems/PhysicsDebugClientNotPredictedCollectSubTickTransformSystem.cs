using System.Collections.Generic;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class PhysicsDebugClientNotPredictedCollectSubTickTransformSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly List<CarModel> _notPredictedCars;

		private readonly List<HelicopterModel> _notPredictedHelicopters;

		private readonly List<BattleCharacterModel> _notPredictedBattleCharacters;

		private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public PhysicsDebugClientNotPredictedCollectSubTickTransformSystem(PhysicsSceneModel physicsSceneModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
