using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Triggers.TriggersEvents;

namespace Models.Systems
{
	public class ClearTriggersEventsSystem : IUpdateSystem
	{
		private readonly ITriggersEventsModel _triggersEvents;

		public ClearTriggersEventsSystem(ITriggersEventsModel triggersEvents)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
