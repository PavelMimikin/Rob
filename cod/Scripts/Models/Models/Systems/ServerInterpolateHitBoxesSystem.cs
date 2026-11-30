using Framework.Ecs.Tick;
using Models.HitBox.Interpolation.Collection;
using Models.Models.HitBoxes;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	public class ServerInterpolateHitBoxesSystem : InterpolateHitBoxesSystem
	{
		public ServerInterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData)
			: base(null, null, null)
		{
		}

		public override void Update(ITick tick)
		{
		}
	}
}
