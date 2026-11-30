using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Events;

namespace Models.Systems
{
	public class ClearEventsSystem : System<EventsModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearEventsSystem()
			: base(0)
		{
		}
	}
}
