using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.WorldEntities;

namespace Models.Systems
{
	public class PhysicsDebugEntitiesTickInitializeSystem : System<int>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private readonly List<CarModel> _notPredictedCars;

		private readonly List<HelicopterModel> _notPredictedHelicopters;

		private readonly List<BattleCharacterModel> _notPredictedBattleCharacters;

		private readonly List<KinematicObjectsControllerModel> _notPredictedKinematicObjectsControllers;

		private readonly ReadOnly.Dictionary<int, CarModel> _cars;

		private readonly ReadOnly.Dictionary<int, HelicopterModel> _helicopters;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		public PhysicsDebugEntitiesTickInitializeSystem(WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, List<BattleCharacterModel> notPredictedBattleCharacters, List<KinematicObjectsControllerModel> notPredictedKinematicObjectsControllers)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
