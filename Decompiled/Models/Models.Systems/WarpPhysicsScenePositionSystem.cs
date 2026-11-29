using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.PhysicsScene;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class WarpPhysicsScenePositionSystem : System<(PhysicsBodyId bodyId, ITransformModel transform, CharacterControllerModel character)>
{
	private const float _eps = 1E-08f;

	private readonly PhysicsSceneModel _sceneModel;

	public WarpPhysicsScenePositionSystem(PhysicsSceneModel sceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
