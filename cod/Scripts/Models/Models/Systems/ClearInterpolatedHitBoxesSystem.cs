using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.Interpolation.Collection;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	public class ClearInterpolatedHitBoxesSystem : IUpdateSystem
	{
		private readonly IInterpolatedHitBoxes _interpolatedHitBoxes;

		private readonly WorldTickData _worldTickData;

		public ClearInterpolatedHitBoxesSystem(IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
