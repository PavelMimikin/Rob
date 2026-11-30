using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.SpecialCollisions;

namespace Models.Systems
{
	public class RegisterSpecialCollisionsSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly SpecialCollisionsModel _specialCollisionsModel;

		public RegisterSpecialCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, SpecialCollisionsModel specialCollisionsModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
