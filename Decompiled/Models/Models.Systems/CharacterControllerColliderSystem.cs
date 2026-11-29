using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.Models.PhysicsScene;

namespace Models.Systems;

public class CharacterControllerColliderSystem : System<(CharacterControllerModel character, CrouchModel crouchModel, KnockoutModel knockoutModel)>
{
	private readonly PhysicsSceneModel _scene;

	public CharacterControllerColliderSystem(PhysicsSceneModel scene)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
