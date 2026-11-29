using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.HitBoxes;
using Models.Models.VehicleTransform;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Systems;

public class VehicleHitBoxSystem : System<(IHitBoxAccessModel accessModel, HitBoxIdModel hitBoxIdModel, PhysicsBodyId bodyId, VehicleTransformModel transform, TransformHitBoxDescription hitBoxDescription)>
{
	private readonly HitBoxesModel _hitBoxes;

	public VehicleHitBoxSystem(HitBoxesModel hitBoxes)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
