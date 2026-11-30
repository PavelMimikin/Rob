using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "linearVelocityModel", "angularVelocityModel" })]
	public class UpdateVehicleVelocitiesFromPhysicsSceneSystem : System<ValueTuple<PhysicsBodyId, VelocityModel, VelocityModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _eps;

		public UpdateVehicleVelocitiesFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel, float eps)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
