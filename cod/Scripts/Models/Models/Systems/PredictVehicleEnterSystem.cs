using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EnterLeaveVehicleRequest;

namespace Models.Systems
{
	public class PredictVehicleEnterSystem : System<EnterLeaveVehicleRequestModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public PredictVehicleEnterSystem()
			: base(0)
		{
		}
	}
}
