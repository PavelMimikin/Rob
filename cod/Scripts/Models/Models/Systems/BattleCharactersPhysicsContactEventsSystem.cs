using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterContactEventsModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Utils.Collections.EventsSet;

namespace Models.Systems
{
	public class BattleCharactersPhysicsContactEventsSystem : System<IEventsSet<BattleCharacterContactEventData>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		public BattleCharactersPhysicsContactEventsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void HandleBodiesContactEvents()
		{
		}
	}
}
