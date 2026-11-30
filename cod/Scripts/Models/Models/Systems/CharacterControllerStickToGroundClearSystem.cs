using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.GroundConstraints;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class CharacterControllerStickToGroundClearSystem : System<GroundConstraintsModel>
	{
		private readonly PhysicsSceneModel _scene;

		public CharacterControllerStickToGroundClearSystem(PhysicsSceneModel scene)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
