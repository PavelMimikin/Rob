using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BodyId;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerWater;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.WaterConstraints;
using Models.References.Character;

namespace Models.Systems;

public class CharacterControllerStickToWaterSystem : System<(PhysicsCharacterConfig description, BodyIdModel bodyIdModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, ICapsuleColliderParamsModel capsuleColliderParams, CharacterControllerWaterModel characterControllerWater, WaterConstraintsModel waterConstraints)>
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
