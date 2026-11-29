using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterControllerWater;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace ClientCore.Systems;

public class CharacterControllerPhysicsPredictionSystem : System<(PhysicsBodyId bodyId, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterControllerGroundModel characterControllerGround, CharacterControllerWaterModel characterControllerWater, ICapsuleColliderParamsModel capsuleColliderParams, PhysicsCharacterConfig physicsCharacterDescription)>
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
