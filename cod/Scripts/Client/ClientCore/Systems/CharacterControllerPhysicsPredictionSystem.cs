using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterControllerWater;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace ClientCore.Systems
{
	[TupleElementNames(new string[] { "bodyId", "characterControllerState", "characterControllerGround", "characterControllerWater", "capsuleColliderParams", "physicsCharacterDescription" })]
	public class CharacterControllerPhysicsPredictionSystem : System<ValueTuple<PhysicsBodyId, IPrimitiveModel<CharacterControllerStateDescription>, CharacterControllerGroundModel, CharacterControllerWaterModel, ICapsuleColliderParamsModel, PhysicsCharacterConfig>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CharacterControllerPhysicsPredictionSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
