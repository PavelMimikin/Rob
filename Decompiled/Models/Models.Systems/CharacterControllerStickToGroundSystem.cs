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

namespace Models.Systems;

public class CharacterControllerStickToGroundSystem : System<(PhysicsCharacterConfig description, BodyIdModel bodyIdModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, ICapsuleColliderParamsModel capsuleColliderParams, CharacterControllerGroundModel characterControllerGroundModel, GroundConstraintsModel groundConstraintsModel, IBattleCharacterStateModel state, IEventModel groundedEvent)>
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
