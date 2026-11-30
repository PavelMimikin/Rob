using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.PhysicsScene;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "transform", "character" })]
	public class WarpPhysicsScenePositionSystem : System<ValueTuple<PhysicsBodyId, ITransformModel, CharacterControllerModel>>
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
}
