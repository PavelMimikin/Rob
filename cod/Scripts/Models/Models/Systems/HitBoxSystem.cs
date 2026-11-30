using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.Data;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.HitBoxes;
using Models.Models.Skeleton;
using Models.Models.SkeletonAnimation;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "accessModel", "hitBoxIdModel", "rigidBodyId", "skeletonModel", "transformModel", "skeletonAnimationModel" })]
	public class HitBoxSystem : System<ValueTuple<IHitBoxAccessModel, HitBoxIdModel, PhysicsBodyId, SkeletonModel, ITransformModel, SkeletonAnimationModel>>
	{
		private readonly HitBoxesModel _hitBoxes;

		private readonly SkeletonHitBoxConfig _hitBoxDescription;

		private readonly SkeletonConfig _skeletonDescription;

		private readonly HitBoxCharactersData _hitBoxCharactersData;

		public HitBoxSystem(HitBoxesModel hitBoxes, SkeletonHitBoxConfig hitBoxDescription, SkeletonConfig skeletonDescription)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
