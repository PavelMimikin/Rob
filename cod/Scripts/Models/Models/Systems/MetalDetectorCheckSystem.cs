using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "triggerBodyId", "signalModel" })]
	public class MetalDetectorCheckSystem : System<ValueTuple<PhysicsBodyId, IPrimitiveModel<bool>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly List<PhysicsBodyId> _touches;

		public MetalDetectorCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool FindEquippedCharactersInsideZone(PhysicsBodyId triggerBodyId)
		{
			return false;
		}

		private bool CheckCharacterHasEquip(BattleCharacterModel model)
		{
			return false;
		}
	}
}
