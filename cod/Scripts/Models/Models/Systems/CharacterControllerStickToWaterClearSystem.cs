using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.WaterConstraints;

namespace Models.Systems
{
	public class CharacterControllerStickToWaterClearSystem : System<WaterConstraintsModel>
	{
		private readonly PhysicsSceneModel _scene;

		public CharacterControllerStickToWaterClearSystem(PhysicsSceneModel scene)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
