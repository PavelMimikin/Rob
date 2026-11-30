using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.HitBoxes;
using Models.Models.VehicleTransform;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "accessModel", "hitBoxIdModel", "bodyId", "transform", "hitBoxDescription" })]
	public class VehicleHitBoxSystem : System<ValueTuple<IHitBoxAccessModel, HitBoxIdModel, PhysicsBodyId, VehicleTransformModel, TransformHitBoxDescription>>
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
}
