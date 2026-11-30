using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class CharacterControllerForwardMovementClearSystem : System<CharacterControllerModel>
	{
		private readonly PhysicsSceneModel _scene;

		public CharacterControllerForwardMovementClearSystem(PhysicsSceneModel scene)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
