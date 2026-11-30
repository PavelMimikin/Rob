using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.HitBoxesDataCollection;
using Models.HitBox.Interpolation.Collection;
using Models.Models.HitBoxes;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	public abstract class InterpolateHitBoxesSystem : IUpdateSystem
	{
		private readonly IInterpolatedHitBoxes _interpolatedHitBoxes;

		private readonly WorldTickData _worldTickData;

		private readonly IHitBoxesDataCollection _hitBoxesDataCollection;

		protected InterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData)
		{
		}

		public abstract void Update(ITick tick);

		protected void Interpolate(long tickPeriod)
		{
		}
	}
}
