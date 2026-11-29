using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterController;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.LastPosition;
using Models.Models.PhysicsScene;
using Models.Models.TransformModel;
using Models.Models.WorldTickData;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class UpdatePhysicsScenePositionSystem : System<(int id, PhysicsBodyId bodyId, ITransformModel transform, CharacterReplicatedTransformModel replicatedTransformModel, LastPositionModel lastPositionModel, CharacterControllerModel characterControllerModel, IBattleCharacterStateModel stateModel)>
{
	private const float _eps = 1E-08f;

	private readonly PhysicsSceneModel _scene;

	private readonly WorldTickData _worldTickData;

	public UpdatePhysicsScenePositionSystem(PhysicsSceneModel scene, WorldTickData worldTickData)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
