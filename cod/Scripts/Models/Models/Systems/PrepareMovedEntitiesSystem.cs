using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	public class PrepareMovedEntitiesSystem : IUpdateSystem
	{
		private readonly WorldTickData _worldTickData;

		public PrepareMovedEntitiesSystem(WorldTickData worldTickData)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
