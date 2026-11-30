using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BodyId;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerGround;
using Models.Models.EventModel;
using Models.Models.GroundConstraints;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "description", "bodyIdModel", "characterControllerState", "capsuleColliderParams", "characterControllerGroundModel", "groundConstraintsModel", "state", "groundedEvent", null })]
	public class CharacterControllerStickToGroundSystem : System<ValueTuple<PhysicsCharacterConfig, BodyIdModel, IPrimitiveModel<CharacterControllerStateDescription>, ICapsuleColliderParamsModel, CharacterControllerGroundModel, GroundConstraintsModel, IBattleCharacterStateModel, ValueTuple<IEventModel>>>
	{
		private readonly PhysicsSceneModel _scene;

		public CharacterControllerStickToGroundSystem(PhysicsSceneModel scene)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
