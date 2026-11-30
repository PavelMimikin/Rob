using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BodyId;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerWater;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.WaterConstraints;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "description", "bodyIdModel", "characterControllerState", "capsuleColliderParams", "characterControllerWater", "waterConstraints" })]
	public class CharacterControllerStickToWaterSystem : System<ValueTuple<PhysicsCharacterConfig, BodyIdModel, IPrimitiveModel<CharacterControllerStateDescription>, ICapsuleColliderParamsModel, CharacterControllerWaterModel, WaterConstraintsModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CharacterControllerStickToWaterSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
