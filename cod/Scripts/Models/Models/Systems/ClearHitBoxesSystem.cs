using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HitBoxes;

namespace Models.Systems
{
	public class ClearHitBoxesSystem : IUpdateSystem
	{
		private readonly HitBoxesModel _hitBoxes;

		public ClearHitBoxesSystem(HitBoxesModel hitBoxes)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
