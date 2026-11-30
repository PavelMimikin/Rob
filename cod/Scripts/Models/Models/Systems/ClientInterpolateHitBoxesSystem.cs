using Framework.Ecs.Tick;
using Models.HitBox.Interpolation.Collection;
using Models.Models.HitBoxes;
using Models.Models.LastSimulatedTickModel;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	public class ClientInterpolateHitBoxesSystem : InterpolateHitBoxesSystem
	{
		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		public ClientInterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData, LastSimulatedTickModel lastSimulatedTickModel)
			: base(null, null, null)
		{
		}

		public override void Update(ITick tick)
		{
		}
	}
}
